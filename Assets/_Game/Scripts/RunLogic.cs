using System;
using System.Collections.Generic;

// Pure run, province data, reward, belt & save model. No UnityEngine here.

[Serializable]
public class ProvinsiData
{
    public string id;
    public string nama;
    public string region;
    public string ibukota;
    public string pusaka;
    public string[] stages;
    public MusuhData[] musuh;
}

[Serializable]
public class MusuhData
{
    public string id;
    public string nama;
    public int hp;
    public int atk;
    public string debuff;
    public string namaDebuff;
    public int every;
    public string[] buff;
    public string[] namaBuff;
    public bool elite;
    public bool penjaga;
}

[Serializable]
public class SaveData
{
    public const int CurrentVersion = 1;
    public const int MaxSabuk = 3;
    public static readonly bool ItemsConsumedOnUse = true;

    public int v = CurrentVersion;
    public List<string> pusaka = new List<string> { "KerisAksara" };
    public List<string> sabuk = new List<string>();
    public List<string> provinsiBebas = new List<string>();
    public List<string> kartu = new List<string>();
    public bool komikPembuka;

    public void EnsureInitialized()
    {
        if (pusaka == null) pusaka = new List<string> { "KerisAksara" };
        if (sabuk == null) sabuk = new List<string>();
        if (provinsiBebas == null) provinsiBebas = new List<string>();
        if (kartu == null) kartu = new List<string>();
    }

    public bool TryAddItem(ItemId id)
    {
        EnsureInitialized();
        if (sabuk.Count >= MaxSabuk) return false;
        sabuk.Add(id.ToString());
        return true;
    }

    public void ReplaceItem(int slot, ItemId id)
    {
        EnsureInitialized();
        if (slot < 0 || slot >= sabuk.Count) return;
        sabuk[slot] = id.ToString();
    }

    public void ConsumeItem(int slot)
    {
        EnsureInitialized();
        if (!ItemsConsumedOnUse) return;
        if (slot < 0 || slot >= sabuk.Count) return;
        sabuk.RemoveAt(slot);
    }

    public List<PusakaId> Loadout()
    {
        EnsureInitialized();
        var list = new List<PusakaId>(Battle.MaxPusaka);
        foreach (var name in pusaka)
        {
            if (list.Count >= Battle.MaxPusaka) break;
            if (Enum.TryParse<PusakaId>(name, out var id) && !list.Contains(id))
                list.Add(id);
        }
        return list;
    }
}

public class Reward
{
    public bool IsItem;
    public Berkah Berkah;
    public ItemId Item;
}

public static class RunLogic
{
    static readonly Berkah[] AllBerkahs = (Berkah[])Enum.GetValues(typeof(Berkah));
    static readonly ItemId[] AllItems = (ItemId[])Enum.GetValues(typeof(ItemId));

    public static List<Enemy> BuildEnemies(ProvinsiData p)
    {
        if (p == null) throw new Exception("ProvinsiData null.");
        if (p.stages == null || p.stages.Length == 0) throw new Exception($"Provinsi '{p.id}' tidak punya stages.");
        if (p.musuh == null || p.musuh.Length == 0) throw new Exception($"Provinsi '{p.id}' tidak punya data musuh.");

        var byId = new Dictionary<string, MusuhData>(p.musuh.Length);
        foreach (var m in p.musuh)
        {
            if (m != null && !string.IsNullOrEmpty(m.id))
                byId[m.id] = m;
        }

        var list = new List<Enemy>(p.stages.Length);
        foreach (var stageId in p.stages)
        {
            if (!byId.TryGetValue(stageId, out var m))
                throw new Exception($"Musuh '{stageId}' tidak ditemukan di provinsi '{p.id}'.");

            Effect[] debuffs = ParseDebuffs(m.debuff, m.id);
            string[] debuffNames = string.IsNullOrEmpty(m.namaDebuff)
                ? Array.Empty<string>()
                : m.namaDebuff.Split('|');

            Effect[] buffs = ParseBuffs(m.buff, m.id);
            string[] buffNames = m.namaBuff ?? Array.Empty<string>();

            list.Add(Battle.NewEnemy(
                m.id,
                m.nama,
                m.hp,
                m.atk,
                debuffs,
                debuffNames,
                m.every,
                buffs,
                buffNames,
                m.elite,
                m.penjaga));
        }
        return list;
    }

    static Effect[] ParseDebuffs(string raw, string enemyId)
    {
        if (string.IsNullOrWhiteSpace(raw)) return Array.Empty<Effect>();
        var parts = raw.Split('|');
        var res = new Effect[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            string s = parts[i].Trim();
            if (!Enum.TryParse<Effect>(s, out var eff) || eff == Effect.None)
                throw new Exception($"Efek debuff tidak dikenal: '{s}' pada musuh '{enemyId}'.");
            res[i] = eff;
        }
        return res;
    }

    static Effect[] ParseBuffs(string[] raw, string enemyId)
    {
        if (raw == null || raw.Length == 0) return Array.Empty<Effect>();
        var res = new Effect[raw.Length];
        for (int i = 0; i < raw.Length; i++)
        {
            string s = raw[i] != null ? raw[i].Trim() : "";
            if (!Enum.TryParse<Effect>(s, out var eff) || eff == Effect.None)
                throw new Exception($"Efek buff tidak dikenal: '{s}' pada musuh '{enemyId}'.");
            res[i] = eff;
        }
        return res;
    }

    public static List<Reward> RollRewards(Battle b, Random r)
    {
        var pool = new List<Berkah>(AllBerkahs.Length);
        foreach (var bk in AllBerkahs)
        {
            if (bk == Berkah.AirKelapa || !b.HasBerkah(bk))
                pool.Add(bk);
        }

        var rewards = new List<Reward>(3);
        for (int i = 0; i < 2 && pool.Count > 0; i++)
        {
            int idx = r.Next(pool.Count);
            rewards.Add(new Reward { IsItem = false, Berkah = pool[idx] });
            pool.RemoveAt(idx);
        }

        rewards.Add(new Reward { IsItem = true, Item = AllItems[r.Next(AllItems.Length)] });
        return rewards;
    }
}

public class BantenRun
{
    public readonly ProvinsiData Provinsi;
    public readonly SaveData Save;
    public readonly Battle Battle;
    readonly Random rng;

    public bool NeedsReward => !Battle.Won && !string.IsNullOrEmpty(Battle.LastDefeatedEnemyName);

    public BantenRun(ProvinsiData p, SaveData save, HashSet<string> dict, int seed)
    {
        Provinsi = p;
        Save = save ?? new SaveData();
        Save.EnsureInitialized();
        rng = new Random(seed ^ 0x5B7A3F19);

        var enemies = RunLogic.BuildEnemies(p);
        Battle = new Battle(dict, seed, enemies);
        Battle.IntermissionHealAmount = Battle.BantenIntermissionHeal;
        foreach (var pid in Save.Loadout())
            Battle.AddPusaka(pid);
    }

    public void ApplyReward(Reward r, int replaceSlot = -1)
    {
        if (r == null) return;
        if (!r.IsItem)
        {
            Battle.AddBerkah(r.Berkah, rng);
            return;
        }

        if (Save.TryAddItem(r.Item)) return;
        if (replaceSlot >= 0 && replaceSlot < Save.sabuk.Count)
            Save.ReplaceItem(replaceSlot, r.Item);
    }

    public bool UseItem(int slot)
    {
        Save.EnsureInitialized();
        if (slot < 0 || slot >= Save.sabuk.Count) return false;
        if (!Enum.TryParse<ItemId>(Save.sabuk[slot], out var id)) return false;
        if (!Battle.UseItem(id)) return false;
        Save.ConsumeItem(slot);
        return true;
    }

    public void OnWin()
    {
        Save.EnsureInitialized();
        if (!string.IsNullOrEmpty(Provinsi.pusaka) && !Save.pusaka.Contains(Provinsi.pusaka))
            Save.pusaka.Add(Provinsi.pusaka);
        if (!string.IsNullOrEmpty(Provinsi.id))
        {
            if (!Save.provinsiBebas.Contains(Provinsi.id))
                Save.provinsiBebas.Add(Provinsi.id);
            if (!Save.kartu.Contains(Provinsi.id))
                Save.kartu.Add(Provinsi.id);
        }
    }
}
