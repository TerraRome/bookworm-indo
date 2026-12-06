using System;
using System.Collections.Generic;

// Pure game rules for one battle. No UnityEngine here so it can be tested outside Unity.

public enum TileKind { Normal, Fire, Heal }

public enum PusakaId { KerisAksara, LontarAntiLowbat, GasingTurbo }

public class Tile
{
    public char Letter;
    public TileKind Kind;
    public bool Locked;     // Genderuwo
    public bool Empty;      // Tuyul stole it; refilled after the player's next action
}

public enum EnemyAction { Attack, Steal, Lock, Charge, Smash }

public class Enemy
{
    public string Name;
    public int MaxHp, Hp, Attack;
    public EnemyAction Ability;   // used every AbilityEvery turns
    public int AbilityEvery;
    public int Turn;
    public EnemyAction Next;      // telegraphed to the player
}

public class Battle
{
    // Letter weights from the frequency of letters in the word list (per 1000 occurrences, rare ones floored to 1).
    static readonly string Letters = "abcdefghijklmnopqrstuvwxyz";
    static readonly int[] Weights = { 90, 16, 7, 17, 59, 4, 25, 10, 51, 5, 34, 24, 30, 61, 23, 21, 1, 38, 31, 30, 28, 2, 3, 1, 8, 1 };
    static readonly int[] Values  = {  1,  2, 3,  2,  1, 4,  2,  3,  1, 4,  1,  2,  1,  1,  2,  2, 5,  1,  1,  1,  2, 5, 4, 5, 3, 5 };
    const string Vowels = "aeiou";

    // Core balancing & pusaka tuning table (TASK-005). Keep all gameplay numbers here.
    public const int Size = 16;
    public const int BasePlayerMaxHp = 100;
    public const int MinWordLength = 3;
    public const int IntermissionHeal = 25;
    public const float FireMultiplier = 1.5f;
    public const int HealTileAmount = 10;
    public const int SmashMultiplier = 3;

    public const int MaxPusaka = 3;
    public const int KerisMinLength = 5;
    public const float KerisDamageMultiplier = 1.25f;
    public const int LontarMaxHpBonus = 20;
    public const int GasingFreeShufflesPerBattle = 2;

    static readonly (string Name, int Hp, int Attack, EnemyAction Ability, int Every)[] PilotEnemies =
    {
        ("Tuyul",     45, 4, EnemyAction.Steal,  2),
        ("Genderuwo", 80, 6, EnemyAction.Lock,   3),
        ("Buto",     130, 7, EnemyAction.Charge, 4),
    };

    public readonly Tile[] Board = new Tile[Size];
    public readonly List<Enemy> Enemies;
    public readonly List<PusakaId> Pusaka = new List<PusakaId>();
    public int EnemyIndex;
    public int PlayerMaxHp = BasePlayerMaxHp;
    public int PlayerHp = BasePlayerMaxHp;
    public int FreeShufflesLeft;
    public string Log = "";

    public int WordsPlayed;
    public string LongestWord = "";
    public int BestHit;
    public int TotalDamage;
    public int Turns;

    public int LastPlayerDamage;
    public int LastPlayerHeal;
    public int LastIntermissionHeal;
    public int LastEnemyDamage;
    public EnemyAction LastEnemyAction;
    public bool LastEnemyActed;
    public bool LastShuffleWasFree;
    public string LastDefeatedEnemyName;

    readonly HashSet<string> dictionary;
    readonly Random rng;

    public Enemy Current => EnemyIndex < Enemies.Count ? Enemies[EnemyIndex] : null;
    public bool Won => Current == null;
    public bool Lost => PlayerHp <= 0;

    public Battle(HashSet<string> dictionary, int seed)
    {
        this.dictionary = dictionary;
        rng = new Random(seed);
        Enemies = new List<Enemy>(PilotEnemies.Length);
        foreach (var e in PilotEnemies)
            Enemies.Add(NewEnemy(e.Name, e.Hp, e.Attack, e.Ability, e.Every));
        for (int i = 0; i < Size; i++) Board[i] = new Tile();
        for (int i = 0; i < Size; i++) Refill(i);
        EnsureVowels();
        PlanNext(Current);
    }

    static Enemy NewEnemy(string name, int hp, int atk, EnemyAction ability, int every) =>
        new Enemy { Name = name, MaxHp = hp, Hp = hp, Attack = atk, Ability = ability, AbilityEvery = every };

    public static int LetterValue(char c) => Values[c - 'a'];

    public static float LengthBonus(int len) =>
        len <= 4 ? 1f + 0.25f * (len - 3) : 2f + 0.5f * (len - 5); // 3:1.0 4:1.25 5:2.0 6:2.5 7:3.0 8:3.5

    public static string PusakaName(PusakaId p) => p switch
    {
        PusakaId.KerisAksara => "Keris Aksara",
        PusakaId.LontarAntiLowbat => "Lontar Anti-Lowbat",
        PusakaId.GasingTurbo => "Gasing Turbo",
        _ => p.ToString()
    };

    public static string PusakaDescription(PusakaId p) => p switch
    {
        PusakaId.KerisAksara => "Kata 5+ huruf makin tajam: damage +25%.",
        PusakaId.LontarAntiLowbat => "HP maks +20. Baterai aman.",
        PusakaId.GasingTurbo => "Kocok gratis 2x tiap pertarungan.",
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
            FreeShufflesLeft = GasingFreeShufflesPerBattle;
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

    public void ResetPerBattlePusaka()
    {
        FreeShufflesLeft = HasPusaka(PusakaId.GasingTurbo) ? GasingFreeShufflesPerBattle : 0;
    }

    // Called when starting the next pilot battle from the map screen (keeps HP, pusaka, and run stats).
    public void PrepareForBattle()
    {
        if (Won || Lost) return;
        ClearLastTurn();
        for (int i = 0; i < Size; i++) Refill(i);
        EnsureVowels();
        ResetPerBattlePusaka();
        Log = "";
    }

    public string WordOf(IList<int> picks)
    {
        var chars = new char[picks.Count];
        for (int i = 0; i < picks.Count; i++) chars[i] = Board[picks[i]].Letter;
        return new string(chars);
    }

    public bool CanPick(int i) => !Board[i].Locked && !Board[i].Empty;

    public int BaseLetterSum(IList<int> picks)
    {
        int sum = 0;
        foreach (var i in picks) sum += LetterValue(Board[i].Letter);
        return sum;
    }

    public bool HasFireTile(IList<int> picks)
    {
        foreach (var i in picks) if (Board[i].Kind == TileKind.Fire) return true;
        return false;
    }

    public static int TurnsUntilAbility(Enemy e)
    {
        if (e == null || e.Next != EnemyAction.Attack) return 0;
        int rem = e.AbilityEvery - (e.Turn % e.AbilityEvery);
        return rem == 0 ? e.AbilityEvery : rem;
    }

    public int Damage(IList<int> picks)
    {
        float dmg = BaseLetterSum(picks) * LengthBonus(picks.Count);
        if (HasFireTile(picks)) dmg *= FireMultiplier;
        if (HasPusaka(PusakaId.KerisAksara) && picks.Count >= KerisMinLength) dmg *= KerisDamageMultiplier;
        return (int)Math.Round(dmg);
    }

    void ClearLastTurn()
    {
        LastPlayerDamage = 0;
        LastPlayerHeal = 0;
        LastIntermissionHeal = 0;
        LastEnemyDamage = 0;
        LastEnemyActed = false;
        LastShuffleWasFree = false;
        LastDefeatedEnemyName = null;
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
        var enemy = Current;
        int dmg = Damage(picks);
        int heal = 0;
        foreach (var i in picks) if (Board[i].Kind == TileKind.Heal) heal += HealTileAmount;
        int hpBefore = PlayerHp;
        PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + heal);
        LastPlayerHeal = PlayerHp - hpBefore;
        LastPlayerDamage = dmg;
        enemy.Hp -= dmg;

        Turns++;
        WordsPlayed++;
        TotalDamage += dmg;
        if (dmg > BestHit) BestHit = dmg;
        if (word.Length > LongestWord.Length) LongestWord = word.ToUpper();

        Log = $"{word.ToUpper()}: {dmg} damage" + (LastPlayerHeal > 0 ? $", sembuh {LastPlayerHeal}" : "") + ".";

        if (picks.Count >= 5) foreach (var t in Board) t.Locked = false; // a long word breaks Genderuwo's lock

        RefillEmpty();
        foreach (var i in picks) Refill(i);
        if (picks.Count >= 6) Board[picks[rng.Next(picks.Count)]].Kind = rng.Next(2) == 0 ? TileKind.Fire : TileKind.Heal;
        EnsureVowels();

        if (enemy.Hp <= 0)
        {
            LastDefeatedEnemyName = enemy.Name;
            Log += $" {enemy.Name} kalah!";
            EnemyIndex++;
            foreach (var t in Board) t.Locked = false;
            if (Current != null)
            {
                int preHeal = PlayerHp;
                PlayerHp = Math.Min(PlayerMaxHp, PlayerHp + IntermissionHeal);
                LastIntermissionHeal = PlayerHp - preHeal;
                if (LastIntermissionHeal > 0) Log += $" (+{LastIntermissionHeal} HP)";
                ResetPerBattlePusaka();
                PlanNext(Current);
            }
            return true;
        }
        EnemyTurn();
        return true;
    }

    // Reroll every usable tile; costs the turn unless Gasing Turbo free shuffle is available.
    public void Shuffle()
    {
        if (Won || Lost) return;
        ClearLastTurn();
        bool free = FreeShufflesLeft > 0;
        if (free) FreeShufflesLeft--;
        LastShuffleWasFree = free;
        if (!free) Turns++;
        RefillEmpty();
        for (int i = 0; i < Size; i++) if (!Board[i].Locked) Refill(i);
        EnsureVowels();
        if (free)
        {
            Log = $"Papan dikocok gratis! (Gasing Turbo: sisa {FreeShufflesLeft})";
            return;
        }
        Log = "Papan diacak.";
        EnemyTurn();
    }

    void EnemyTurn()
    {
        var e = Current;
        LastEnemyActed = true;
        LastEnemyAction = e.Next;
        switch (e.Next)
        {
            case EnemyAction.Attack: Hit(e.Attack, $"{e.Name} menyerang"); break;
            case EnemyAction.Smash: Hit(e.Attack * SmashMultiplier, $"{e.Name} pakai Full Smash"); break;
            case EnemyAction.Charge: Log += $" {e.Name} siap-siap Full Smash..."; break;
            case EnemyAction.Steal:
            {
                var free = Usable();
                if (free.Count > 0) { var t = Board[free[rng.Next(free.Count)]]; t.Empty = true; t.Kind = TileKind.Normal; }
                Log += $" {e.Name} pakai Nyolong Dikit!";
                break;
            }
            case EnemyAction.Lock:
            {
                var free = Usable();
                for (int n = 0; n < 2 && free.Count > 0; n++) { int k = rng.Next(free.Count); Board[free[k]].Locked = true; free.RemoveAt(k); }
                Log += $" {e.Name} pakai Ghosting! 2 ubin dikunci (kata 5+ huruf membukanya).";
                break;
            }
        }
        PlanNext(e);
    }

    void Hit(int dmg, string text)
    {
        int before = PlayerHp;
        PlayerHp = Math.Max(0, PlayerHp - dmg);
        LastEnemyDamage = before - PlayerHp;
        Log += $" {text}: -{dmg} HP.";
    }

    static void PlanNext(Enemy e)
    {
        if (e.Next == EnemyAction.Charge) { e.Next = EnemyAction.Smash; return; }
        e.Turn++;
        e.Next = e.Turn % e.AbilityEvery == 0 ? e.Ability : EnemyAction.Attack;
    }

    List<int> Usable()
    {
        var list = new List<int>();
        for (int i = 0; i < Size; i++) if (CanPick(i)) list.Add(i);
        return list;
    }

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
