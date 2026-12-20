using System;
using System.Collections.Generic;

// Pure game rules for one battle. No UnityEngine here so it can be tested outside Unity.

public enum TileKind { Normal, Fire, Heal }

public enum PusakaId { KerisAksara, LontarAntiLowbat, GasingTurbo, GolokCiomas }

public enum Effect
{
    None,
    // Debuffs
    CuriHuruf,
    KunciUbin,
    Racun,
    Bisu,
    Kabut,
    Retak,
    AcakPaksa,
    KumpulTenaga,
    // Passive buffs
    Perisai,
    Regenerasi,
    Amuk,
    KebalKataPendek,
    PanggilTeman
}

public enum Berkah
{
    HurufEmas,
    ApiPembuka,
    TamengDaun,
    NapasPanjang,
    JamuKunyit,
    MataElang,
    LidahTajam,
    KocokGratis,
    AirKelapa
}

public enum ItemId
{
    JamuSehat,
    DaunSirih,
    SambalPedas
}

public class Tile
{
    public char Letter;
    public TileKind Kind;
    public bool Locked;     // KunciUbin (Genderuwo / Banteng)
    public bool Empty;      // CuriHuruf / Bisu; refilled after the player's next action
    public bool Cracked;    // Retak (Badak Jawa)
    public int Fog;         // Kabut: remaining turns hidden & unpickable
}

public enum EnemyAction { Attack, Debuff, Smash }

public struct DamageInfo
{
    public int Raw;
    public int Final;
    public bool Cracked;
    public bool CrackIgnored;
    public bool ShortImmune;
    public int ShieldAbsorb;
    public string Reason;
}

public class Enemy
{
    public string Id;
    public string Name;
    public int MaxHp, Hp, Attack;
    public Effect[] Debuffs;
    public string[] DebuffNames;
    public List<Effect> Buffs;
    public string[] BuffNames;
    public int AbilityEvery;
    public int DebuffIndex;
    public int Shield;
    public bool Elite, Penjaga;
    public int SummonTurns;
    public int Turn;
    public EnemyAction Next; // telegraphed to the player

    public Effect NextEffect =>
        Next == EnemyAction.Debuff && Debuffs != null && Debuffs.Length > 0
            ? Debuffs[DebuffIndex % Debuffs.Length]
            : Effect.None;

    public string NextDebuffName
    {
        get
        {
            if (DebuffNames != null && DebuffNames.Length > 0)
                return DebuffNames[DebuffIndex % DebuffNames.Length];
            if (Debuffs != null && Debuffs.Length > 0)
                return Debuffs[DebuffIndex % Debuffs.Length].ToString();
            return "";
        }
    }

    public bool HasBuff(Effect e) => Buffs != null && Buffs.Contains(e);
}

public class Battle
{
    // Letter weights from the frequency of letters in the word list (per 1000 occurrences, rare ones floored to 1).
    static readonly string Letters = "abcdefghijklmnopqrstuvwxyz";
    static readonly int[] Weights = { 90, 16, 7, 17, 59, 4, 25, 10, 51, 5, 34, 24, 30, 61, 23, 21, 1, 38, 31, 30, 28, 2, 3, 1, 8, 1 };
    static readonly int[] Values  = {  1,  2, 3,  2,  1, 4,  2,  3,  1, 4,  1,  2,  1,  1,  2,  2, 5,  1,  1,  1,  2, 5, 4, 5, 3, 5 };
    const string Vowels = "aeiou";

    // Core balancing, kotak bumbu, pusaka, berkah & item tuning table. Keep all gameplay numbers here.
    public const int Size = 16;
    public const int BasePlayerMaxHp = 100;
    public const int MinWordLength = 3;
    public const int IntermissionHeal = 25;
    public const int BantenIntermissionHeal = 10;
    public const float FireMultiplier = 1.5f;
    public const int HealTileAmount = 10;
    public const int SmashMultiplier = 3;

    // Kotak bumbu effect constants (TASK-008)
    public const float RetakMultiplier = 0.6f;
    public const int RetakTiles = 3;
    public const int KunciTiles = 2;
    public const int RacunDamage = 3;
    public const int RacunTurns = 3;
    public const int KabutTiles = 3;
    public const int KabutTurns = 2;
    public const int PerisaiAmount = 12;
    public const int RegenAmount = 3;
    public const float AmukMultiplier = 1.5f;
    public const int KebalMaxLength = 4;
    public const int PanggilTemanDamage = 2;
    public const int PanggilTemanTurns = 3;

    // Pusaka constants
    public const int MaxPusaka = 3;
    public const int KerisMinLength = 5;
    public const float KerisDamageMultiplier = 1.25f;
    public const int GolokMinLength = 5;
    public const float GolokDamageMultiplier = 1.10f;
    public const int LontarMaxHpBonus = 20;
    public const int GasingFreeShufflesPerBattle = 2;

    // Berkah & Item constants
    public const int HurufEmasMinValue = 4;
    public const int HurufEmasMultiplier = 2;
    public const int NapasPanjangHpBonus = 15;
    public const int JamuKunyitMinLength = 5;
    public const int JamuKunyitHeal = 5;
    public const int LidahTajamLength = 4;
    public const float LidahTajamMultiplier = 1.2f;
    public const int KocokGratisBonus = 1;
    public const int AirKelapaHeal = 30;
    public const int JamuSehatHeal = 30;
    public const float SambalPedasMultiplier = 2f;

    static readonly (string Name, int Hp, int Attack, Effect Debuff, string DebuffName, int Every)[] PilotEnemies =
    {
        ("Tuyul",     45, 4, Effect.CuriHuruf,    "Nyolong Dikit", 2),
        ("Genderuwo", 80, 6, Effect.KunciUbin,    "Ghosting",      3),
        ("Buto",     130, 7, Effect.KumpulTenaga, "Full Smash",    4),
    };

    public readonly Tile[] Board = new Tile[Size];
    public readonly List<Enemy> Enemies;
    public readonly List<PusakaId> Pusaka = new List<PusakaId>();
    public readonly List<Berkah> Berkahs = new List<Berkah>();
    public int EnemyIndex;
    public int PlayerMaxHp = BasePlayerMaxHp;
    public int PlayerHp = BasePlayerMaxHp;
    public int IntermissionHealAmount = IntermissionHeal;
    public int FreeShufflesLeft;
    public int PoisonTurns;
    public bool TamengReady;
    public char GoldLetter;
    public bool ItemUsedThisTurn;
    public bool SambalArmed;
    public string Log = "";

    public int WordsPlayed;
    public string LongestWord = "";
    public int BestHit;
    public int TotalDamage;
    public int Turns;

    public DamageInfo LastDamageInfo;
    public int LastPlayerDamage;
    public int LastPlayerHeal;
    public int LastIntermissionHeal;
    public int LastEnemyDamage;
    public int LastSummonDamage;
    public int LastPoisonDamage;
    public int LastRegen;
    public EnemyAction LastEnemyAction;
    public Effect LastEnemyEffect;
    public bool LastEnemyActed;
    public bool LastTamengBlocked;
    public bool LastShuffleWasFree;
    public string LastDefeatedEnemyName;

    readonly HashSet<string> dictionary;
    readonly Random rng;

    public Enemy Current => EnemyIndex < Enemies.Count ? Enemies[EnemyIndex] : null;
    public bool Won => Current == null;
    public bool Lost => PlayerHp <= 0;

    public Battle(HashSet<string> dictionary, int seed, List<Enemy> enemies = null)
    {
        this.dictionary = dictionary;
        rng = new Random(seed);
        if (enemies != null)
        {
            Enemies = new List<Enemy>(enemies);
        }
        else
        {
            Enemies = new List<Enemy>(PilotEnemies.Length);
            foreach (var e in PilotEnemies)
                Enemies.Add(NewEnemy(null, e.Name, e.Hp, e.Attack, new[] { e.Debuff }, new[] { e.DebuffName }, e.Every, null, null));
        }

        for (int i = 0; i < Size; i++) Board[i] = new Tile();
        for (int i = 0; i < Size; i++) Refill(i);
        EnsureVowels();
        BeginBattle();
        if (Current != null) PlanNext(Current, false);
    }

    public static Enemy NewEnemy(
        string id,
        string name,
        int hp,
        int atk,
        Effect[] debuffs,
        string[] debuffNames,
        int every,
        Effect[] buffs,
        string[] buffNames,
        bool elite = false,
        bool penjaga = false)
    {
        var buffList = buffs != null ? new List<Effect>(buffs) : new List<Effect>();
        int shield = buffList.Contains(Effect.Perisai) ? PerisaiAmount : 0;
        return new Enemy
        {
            Id = id,
            Name = name,
            MaxHp = hp,
            Hp = hp,
            Attack = atk,
            Debuffs = debuffs ?? Array.Empty<Effect>(),
            DebuffNames = debuffNames ?? Array.Empty<string>(),
            Buffs = buffList,
            BuffNames = buffNames ?? Array.Empty<string>(),
            AbilityEvery = every,
            Shield = shield,
            Elite = elite,
            Penjaga = penjaga
        };
    }

    public static int LetterValue(char c) => Values[c - 'a'];

    public static float LengthBonus(int len) =>
        len <= 4 ? 1f + 0.25f * (len - 3) : 2f + 0.5f * (len - 5); // 3:1.0 4:1.25 5:2.0 6:2.5 7:3.0 8:3.5

    public static string PusakaName(PusakaId p) => p switch
    {
        PusakaId.KerisAksara => "Keris Aksara",
        PusakaId.LontarAntiLowbat => "Lontar Anti-Lowbat",
        PusakaId.GasingTurbo => "Gasing Turbo",
        PusakaId.GolokCiomas => "Golok Ciomas",
        _ => p.ToString()
    };

    public static string PusakaDescription(PusakaId p) => p switch
    {
        PusakaId.KerisAksara => "Kata 5+ huruf makin tajam: damage +25%.",
        PusakaId.LontarAntiLowbat => "HP maks +20. Baterai aman.",
        PusakaId.GasingTurbo => "Kocok gratis 2x tiap pertarungan.",
        PusakaId.GolokCiomas => "Golok Ciomas: ubin retak tak mempan, kata 5+ huruf lebih tajam.",
        _ => ""
    };

    public static string BerkahName(Berkah b) => b switch
    {
        Berkah.HurufEmas => "Huruf Emas",
        Berkah.ApiPembuka => "Api Pembuka",
        Berkah.TamengDaun => "Tameng Daun",
        Berkah.NapasPanjang => "Napas Panjang",
        Berkah.JamuKunyit => "Jamu Kunyit",
        Berkah.MataElang => "Mata Elang",
        Berkah.LidahTajam => "Lidah Tajam",
        Berkah.KocokGratis => "Kocok Gratis",
        Berkah.AirKelapa => "Air Kelapa",
        _ => b.ToString()
    };

    public static string BerkahDescription(Berkah b) => b switch
    {
        Berkah.HurufEmas => "1 huruf langka acak (nilai >= 4) bernilai x2.",
        Berkah.ApiPembuka => "Tiap pertarungan mulai dengan 1 ubin Api.",
        Berkah.TamengDaun => "Serangan musuh pertama tiap pertarungan ditahan.",
        Berkah.NapasPanjang => "+15 HP maksimum dan +15 HP sekarang.",
        Berkah.JamuKunyit => "+5 HP setiap kata 5+ huruf.",
        Berkah.MataElang => "Kebal Kabut.",
        Berkah.LidahTajam => "Kata 4 huruf +20% damage.",
        Berkah.KocokGratis => "1 kocok gratis tiap pertarungan.",
        Berkah.AirKelapa => "Langsung pulih 30 HP.",
        _ => ""
    };

    public static string ItemName(ItemId id) => id switch
    {
        ItemId.JamuSehat => "Jamu Sehat",
        ItemId.DaunSirih => "Daun Sirih",
        ItemId.SambalPedas => "Sambal Pedas",
        _ => id.ToString()
    };

    public static string ItemDescription(ItemId id) => id switch
    {
        ItemId.JamuSehat => "Pulih 30 HP.",
        ItemId.DaunSirih => "Hapus semua debuff; ubin retak, kabut, terkunci, dan kosong kembali normal.",
        ItemId.SambalPedas => "Kata berikutnya damage x2.",
        _ => ""
    };

    public bool HasPusaka(PusakaId p) => Pusaka.Contains(p);

    public bool AddPusaka(PusakaId p)
    {
        if (Pusaka.Count >= MaxPusaka || Pusaka.Contains(p)) return false;
        Pusaka.Add(p);
        if (p == PusakaId.LontarAntiLowbat)
        {
            PlayerMaxHp += LontarMaxHpBonus;
            PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + LontarMaxHpBonus);
        }
        else if (p == PusakaId.GasingTurbo)
        {
            FreeShufflesLeft += GasingFreeShufflesPerBattle;
        }
        return true;
    }

    public List<PusakaId> AvailablePusaka()
    {
        var list = new List<PusakaId>(MaxPusaka);
        if (!Pusaka.Contains(PusakaId.KerisAksara)) list.Add(PusakaId.KerisAksara);
        if (!Pusaka.Contains(PusakaId.LontarAntiLowbat)) list.Add(PusakaId.LontarAntiLowbat);
        if (!Pusaka.Contains(PusakaId.GasingTurbo)) list.Add(PusakaId.GasingTurbo);
        return list;
    }

    public bool HasBerkah(Berkah b) => Berkahs.Contains(b);

    public void AddBerkah(Berkah b, Random r)
    {
        if (b == Berkah.AirKelapa)
        {
            PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + AirKelapaHeal);
            return;
        }

        bool added = !Berkahs.Contains(b);
        if (added) Berkahs.Add(b);

        if (b == Berkah.HurufEmas)
        {
            var rare = new List<char>();
            for (int i = 0; i < Letters.Length; i++)
                if (Values[i] >= HurufEmasMinValue) rare.Add(Letters[i]);
            var rr = r ?? rng;
            GoldLetter = rare[rr.Next(rare.Count)];
        }
        else if (b == Berkah.ApiPembuka && added)
        {
            PlaceOpeningFire();
        }
        else if (b == Berkah.NapasPanjang)
        {
            PlayerMaxHp += NapasPanjangHpBonus;
            PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + NapasPanjangHpBonus);
        }
        else if (b == Berkah.KocokGratis)
        {
            FreeShufflesLeft += KocokGratisBonus;
        }
        else if (b == Berkah.TamengDaun)
        {
            TamengReady = true;
        }
    }

    void PlaceOpeningFire()
    {
        var normals = new List<int>();
        for (int i = 0; i < Size; i++)
            if (CanPick(i) && Board[i].Kind == TileKind.Normal) normals.Add(i);
        if (normals.Count > 0)
            Board[normals[rng.Next(normals.Count)]].Kind = TileKind.Fire;
    }

    void BeginBattle()
    {
        for (int i = 0; i < Size; i++)
        {
            Board[i].Locked = false;
            Board[i].Cracked = false;
            Board[i].Fog = 0;
        }
        PoisonTurns = 0;
        ItemUsedThisTurn = false;
        TamengReady = HasBerkah(Berkah.TamengDaun);
        FreeShufflesLeft =
            (HasPusaka(PusakaId.GasingTurbo) ? GasingFreeShufflesPerBattle : 0) +
            (HasBerkah(Berkah.KocokGratis) ? KocokGratisBonus : 0);

        if (HasBerkah(Berkah.ApiPembuka)) PlaceOpeningFire();
    }

    // Called when starting the next pilot battle from the map screen (keeps HP, pusaka, berkah, and run stats).
    public void PrepareForBattle()
    {
        if (Won || Lost) return;
        ClearLastTurn();
        for (int i = 0; i < Size; i++) Refill(i);
        EnsureVowels();
        BeginBattle();
        Log = "";
    }

    public string WordOf(IList<int> picks)
    {
        var chars = new char[picks.Count];
        for (int i = 0; i < picks.Count; i++) chars[i] = Board[picks[i]].Letter;
        return new string(chars);
    }

    public bool CanPick(int i) => !Board[i].Locked && !Board[i].Empty && Board[i].Fog == 0;

    public int BaseLetterSum(IList<int> picks)
    {
        int sum = 0;
        foreach (var i in picks)
        {
            char c = Board[i].Letter;
            int v = LetterValue(c);
            if (GoldLetter != '\0' && c == GoldLetter) v *= HurufEmasMultiplier;
            sum += v;
        }
        return sum;
    }

    public bool HasFireTile(IList<int> picks)
    {
        foreach (var i in picks) if (Board[i].Kind == TileKind.Fire) return true;
        return false;
    }

    public static int TurnsUntilAbility(Enemy e)
    {
        if (e == null || e.AbilityEvery <= 0 || e.Debuffs == null || e.Debuffs.Length == 0 || e.Next != EnemyAction.Attack) return 0;
        int rem = e.AbilityEvery - (e.Turn % e.AbilityEvery);
        return rem == 0 ? e.AbilityEvery : rem;
    }

    public DamageInfo DamagePreview(IList<int> picks)
    {
        var info = new DamageInfo();
        if (picks == null || picks.Count == 0)
        {
            info.Reason = "";
            return info;
        }

        float dmg = BaseLetterSum(picks) * LengthBonus(picks.Count);
        if (HasFireTile(picks)) dmg *= FireMultiplier;
        if (HasPusaka(PusakaId.KerisAksara) && picks.Count >= KerisMinLength) dmg *= KerisDamageMultiplier;
        if (HasPusaka(PusakaId.GolokCiomas) && picks.Count >= GolokMinLength) dmg *= GolokDamageMultiplier;
        if (HasBerkah(Berkah.LidahTajam) && picks.Count == LidahTajamLength) dmg *= LidahTajamMultiplier;
        if (SambalArmed) dmg *= SambalPedasMultiplier;

        int raw = (int)Math.Round(dmg);
        int finalDmg = raw;

        bool hasCracked = false;
        foreach (var i in picks)
        {
            if (Board[i].Cracked) { hasCracked = true; break; }
        }

        if (hasCracked)
        {
            if (HasPusaka(PusakaId.GolokCiomas))
            {
                info.CrackIgnored = true;
            }
            else
            {
                info.Cracked = true;
                finalDmg = (int)Math.Round(dmg * RetakMultiplier);
            }
        }

        if (Current != null && Current.HasBuff(Effect.KebalKataPendek) && picks.Count <= KebalMaxLength)
        {
            finalDmg = 0;
            info.ShortImmune = true;
        }

        info.Raw = raw;
        info.Final = finalDmg;
        info.ShieldAbsorb = Current != null ? Math.Min(Current.Shield, finalDmg) : 0;

        var reasons = new List<string>(4);
        if (info.Cracked) reasons.Add("Retak x0,6");
        if (info.CrackIgnored) reasons.Add("Golok: retak tak mempan");
        if (info.ShortImmune) reasons.Add("Kebal kata pendek!");
        if (info.ShieldAbsorb > 0) reasons.Add($"Perisai menyerap {info.ShieldAbsorb}");
        info.Reason = string.Join(", ", reasons);
        return info;
    }

    public int Damage(IList<int> picks) => DamagePreview(picks).Final;

    void ClearLastTurn()
    {
        LastDamageInfo = default;
        LastPlayerDamage = 0;
        LastPlayerHeal = 0;
        LastIntermissionHeal = 0;
        LastEnemyDamage = 0;
        LastSummonDamage = 0;
        LastPoisonDamage = 0;
        LastRegen = 0;
        LastEnemyEffect = Effect.None;
        LastEnemyActed = false;
        LastTamengBlocked = false;
        LastShuffleWasFree = false;
        LastDefeatedEnemyName = null;
    }

    // Use a belt item without spending the turn (max 1 item per turn).
    public bool UseItem(ItemId id)
    {
        if (Won || Lost) { Log = "Pertarungan sudah selesai."; return false; }
        if (ItemUsedThisTurn) { Log = "Maksimal 1 item per giliran."; return false; }

        ItemUsedThisTurn = true;
        switch (id)
        {
            case ItemId.JamuSehat:
            {
                int pre = PlayerHp;
                PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + JamuSehatHeal);
                int healed = PlayerHp - pre;
                Log = $"Jamu Sehat dipakai: +{healed} HP.";
                break;
            }
            case ItemId.DaunSirih:
            {
                for (int i = 0; i < Size; i++)
                {
                    Board[i].Locked = false;
                    Board[i].Cracked = false;
                    Board[i].Fog = 0;
                    if (Board[i].Empty) Refill(i);
                }
                PoisonTurns = 0;
                if (Current != null) Current.SummonTurns = 0;
                EnsureVowels();
                Log = "Daun Sirih dipakai: semua debuff dan ubin dibersihkan.";
                break;
            }
            case ItemId.SambalPedas:
            {
                SambalArmed = true;
                Log = "Sambal Pedas dipakai: kata berikutnya damage x2!";
                break;
            }
        }
        return true;
    }

    // Returns false (and sets Log) if the word is rejected; the turn is not spent.
    public bool Submit(IList<int> picks)
    {
        if (Won || Lost) return false;
        if (picks.Count < MinWordLength) { Log = $"Kata minimal {MinWordLength} huruf."; return false; }
        foreach (var i in picks) if (!CanPick(i)) { Log = "Ada ubin yang tidak bisa dipakai."; return false; }
        string word = WordOf(picks);
        if (!dictionary.Contains(word)) { Log = $"\"{word.ToUpper()}\" tidak ada di kamus."; return false; }

        ClearLastTurn();
        ItemUsedThisTurn = false;

        var enemy = Current;
        var info = DamagePreview(picks);
        LastDamageInfo = info;

        int absorb = info.ShieldAbsorb;
        enemy.Shield -= absorb;
        int hpDmg = info.Final - absorb;

        int heal = 0;
        foreach (var i in picks) if (Board[i].Kind == TileKind.Heal) heal += HealTileAmount;
        if (HasBerkah(Berkah.JamuKunyit) && picks.Count >= JamuKunyitMinLength) heal += JamuKunyitHeal;

        int hpBefore = PlayerHp;
        PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + heal);
        LastPlayerHeal = PlayerHp - hpBefore;
        LastPlayerDamage = hpDmg;
        enemy.Hp -= hpDmg;
        SambalArmed = false;

        Turns++;
        WordsPlayed++;
        TotalDamage += hpDmg;
        if (hpDmg > BestHit) BestHit = hpDmg;
        if (word.Length > LongestWord.Length) LongestWord = word.ToUpper();

        Log = $"{word.ToUpper()}: {hpDmg} damage"
            + (!string.IsNullOrEmpty(info.Reason) ? $" ({info.Reason})" : "")
            + (LastPlayerHeal > 0 ? $", sembuh {LastPlayerHeal}" : "")
            + ".";

        if (picks.Count >= 5) foreach (var t in Board) t.Locked = false; // a long word breaks KunciUbin

        RefillEmpty();
        foreach (var i in picks) Refill(i);
        if (picks.Count >= 6) Board[picks[rng.Next(picks.Count)]].Kind = rng.Next(2) == 0 ? TileKind.Fire : TileKind.Heal;
        EnsureVowels();

        if (enemy.Hp <= 0)
        {
            LastDefeatedEnemyName = enemy.Name;
            Log += !string.IsNullOrEmpty(enemy.Id)
                ? $" Topeng robek! {enemy.Name} dibebaskan!"
                : $" {enemy.Name} kalah!";
            EnemyIndex++;
            if (Current != null)
            {
                int preHeal = PlayerHp;
                PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + IntermissionHealAmount);
                LastIntermissionHeal = PlayerHp - preHeal;
                if (LastIntermissionHeal > 0) Log += $" (+{LastIntermissionHeal} HP)";
                BeginBattle();
                PlanNext(Current, false);
            }
            return true;
        }
        EnemyTurn();
        return true;
    }

    // Reroll every usable tile; costs the turn unless free shuffle is available.
    public void Shuffle()
    {
        if (Won || Lost) return;
        ClearLastTurn();
        ItemUsedThisTurn = false;
        bool free = FreeShufflesLeft > 0;
        if (free) FreeShufflesLeft--;
        LastShuffleWasFree = free;
        if (!free) Turns++;
        RefillEmpty();
        for (int i = 0; i < Size; i++) if (!KeepsOnShuffle(i)) Refill(i);
        EnsureVowels();
        if (free)
        {
            Log = $"Papan dikocok gratis! (sisa {FreeShufflesLeft})";
            return;
        }
        Log = "Papan diacak.";
        EnemyTurn();
    }

    void EnemyTurn()
    {
        var e = Current;
        for (int i = 0; i < Size; i++)
            if (Board[i].Fog > 0) Board[i].Fog--;

        LastEnemyActed = true;
        LastEnemyAction = e.Next;
        LastEnemyEffect = Effect.None;
        bool charged = false;

        switch (e.Next)
        {
            case EnemyAction.Attack:
            {
                if (TamengReady)
                {
                    TamengReady = false;
                    LastTamengBlocked = true;
                    Log += $" Tameng Daun menahan serangan {e.Name}!";
                }
                else
                {
                    int atk = e.Attack;
                    if (e.HasBuff(Effect.Amuk) && e.Hp * 2 < e.MaxHp)
                        atk = (int)Math.Round(e.Attack * AmukMultiplier);
                    Hit(atk, $"{e.Name} menyerang");
                }
                break;
            }
            case EnemyAction.Smash:
            {
                if (TamengReady)
                {
                    TamengReady = false;
                    LastTamengBlocked = true;
                    Log += $" Tameng Daun menahan serangan {e.Name}!";
                }
                else
                {
                    Hit(e.Attack * SmashMultiplier, $"{e.Name} pakai Full Smash");
                }
                break;
            }
            case EnemyAction.Debuff:
            {
                Effect eff = e.NextEffect;
                string debName = e.NextDebuffName;
                LastEnemyEffect = eff;
                e.DebuffIndex++;
                ApplyDebuff(e, eff, debName, out charged);
                if (e.HasBuff(Effect.PanggilTeman))
                    e.SummonTurns = PanggilTemanTurns;
                break;
            }
        }

        if (e.SummonTurns > 0)
        {
            int lost = DamagePlayer(PanggilTemanDamage);
            LastSummonDamage = lost;
            e.SummonTurns--;
            if (lost > 0) Log += $" Kawanan menyerang: -{lost} HP.";
        }

        if (PoisonTurns > 0)
        {
            int lost = DamagePlayer(RacunDamage);
            LastPoisonDamage = lost;
            PoisonTurns--;
            if (lost > 0) Log += $" Racun: -{lost} HP.";
        }

        if (e.HasBuff(Effect.Regenerasi) && e.Hp > 0)
        {
            int pre = e.Hp;
            e.Hp = Math.Min(e.MaxHp, e.Hp + RegenAmount);
            LastRegen = e.Hp - pre;
            if (LastRegen > 0) Log += $" {e.Name} pulih +{LastRegen} HP.";
        }

        PlanNext(e, charged);
    }

    void ApplyDebuff(Enemy e, Effect eff, string debName, out bool charged)
    {
        charged = false;
        switch (eff)
        {
            case Effect.CuriHuruf:
            {
                var free = Usable();
                if (free.Count > 0)
                {
                    var t = Board[free[rng.Next(free.Count)]];
                    t.Empty = true;
                    t.Kind = TileKind.Normal;
                    t.Cracked = false;
                }
                Log += $" {e.Name} pakai {debName}!";
                break;
            }
            case Effect.KunciUbin:
            {
                var free = Usable();
                for (int n = 0; n < KunciTiles && free.Count > 0; n++)
                {
                    int k = rng.Next(free.Count);
                    Board[free[k]].Locked = true;
                    free.RemoveAt(k);
                }
                Log += $" {e.Name} pakai {debName}! {KunciTiles} ubin dikunci (kata 5+ huruf membukanya).";
                break;
            }
            case Effect.Racun:
            {
                PoisonTurns = RacunTurns;
                Log += $" {e.Name} pakai {debName}! Terkena racun ({RacunTurns} giliran).";
                break;
            }
            case Effect.Bisu:
            {
                var free = Usable();
                var vowelTiles = new List<int>();
                foreach (var idx in free)
                    if (Vowels.IndexOf(Board[idx].Letter) >= 0) vowelTiles.Add(idx);
                if (vowelTiles.Count > 0)
                {
                    var t = Board[vowelTiles[rng.Next(vowelTiles.Count)]];
                    t.Empty = true;
                    t.Kind = TileKind.Normal;
                    t.Cracked = false;
                }
                Log += $" {e.Name} pakai {debName}!";
                break;
            }
            case Effect.Kabut:
            {
                if (HasBerkah(Berkah.MataElang))
                {
                    Log += $" Mata Elang menembus {debName}!";
                }
                else
                {
                    var free = Usable();
                    for (int n = 0; n < KabutTiles && free.Count > 0; n++)
                    {
                        int k = rng.Next(free.Count);
                        Board[free[k]].Fog = KabutTurns;
                        free.RemoveAt(k);
                    }
                    Log += $" {e.Name} pakai {debName}! {KabutTiles} ubin tertutup kabut.";
                }
                break;
            }
            case Effect.Retak:
            {
                var free = Usable();
                for (int n = 0; n < RetakTiles && free.Count > 0; n++)
                {
                    int k = rng.Next(free.Count);
                    Board[free[k]].Cracked = true;
                    free.RemoveAt(k);
                }
                Log += $" {e.Name} pakai {debName}! {RetakTiles} ubin retak.";
                break;
            }
            case Effect.AcakPaksa:
            {
                for (int i = 0; i < Size; i++)
                    if (!KeepsOnShuffle(i)) Refill(i);
                EnsureVowels();
                Log += $" {e.Name} pakai {debName}! Papan diacak paksa.";
                break;
            }
            case Effect.KumpulTenaga:
            {
                charged = true;
                Log += $" {e.Name} siap-siap {debName}...";
                break;
            }
        }
    }

    int DamagePlayer(int dmg)
    {
        int before = PlayerHp;
        PlayerHp = Math.Max(0, PlayerHp - dmg);
        int lost = before - PlayerHp;
        LastEnemyDamage += lost;
        return lost;
    }

    void Hit(int dmg, string text)
    {
        DamagePlayer(dmg);
        Log += $" {text}: -{dmg} HP.";
    }

    static void PlanNext(Enemy e, bool justCharged)
    {
        if (justCharged)
        {
            e.Next = EnemyAction.Smash;
            return;
        }
        e.Turn++;
        bool hasDebuff = e.AbilityEvery > 0 && e.Debuffs != null && e.Debuffs.Length > 0;
        e.Next = hasDebuff && e.Turn % e.AbilityEvery == 0 ? EnemyAction.Debuff : EnemyAction.Attack;
    }

    List<int> Usable()
    {
        var list = new List<int>();
        for (int i = 0; i < Size; i++) if (CanPick(i)) list.Add(i);
        return list;
    }

    // Locked, cracked and fogged tiles survive any shuffle; only Daun Sirih clears them (Terra, 2026-12-20).
    bool KeepsOnShuffle(int i) => Board[i].Locked || Board[i].Cracked || Board[i].Fog > 0;

    void RefillEmpty()
    {
        for (int i = 0; i < Size; i++) if (Board[i].Empty) Refill(i);
    }

    void Refill(int i)
    {
        int total = 0;
        foreach (var w in Weights) total += w;
        int r = rng.Next(total);
        int k = 0;
        while (r >= Weights[k]) r -= Weights[k++];
        Board[i].Letter = Letters[k];
        Board[i].Kind = TileKind.Normal;
        Board[i].Empty = false;
        Board[i].Locked = false;
        Board[i].Cracked = false;
        Board[i].Fog = 0;
    }

    // Avoid dead boards: keep at least 4 vowels among usable tiles.
    void EnsureVowels()
    {
        var consonants = new List<int>();
        int vowels = 0;
        for (int i = 0; i < Size; i++)
        {
            if (!CanPick(i)) continue;
            if (Vowels.IndexOf(Board[i].Letter) >= 0) vowels++;
            else if (Board[i].Kind == TileKind.Normal) consonants.Add(i);
        }
        while (vowels < 4 && consonants.Count > 0)
        {
            int k = rng.Next(consonants.Count);
            Board[consonants[k]].Letter = Vowels[rng.Next(Vowels.Length)];
            consonants.RemoveAt(k);
            vowels++;
        }
    }
}
