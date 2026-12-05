using System;
using System.Collections.Generic;

// Pure game rules for one battle. No UnityEngine here so it can be tested outside Unity.

public enum TileKind { Normal, Fire, Heal }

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

    public const int Size = 16;
    public const int PlayerMaxHp = 100;
    public const int MinWordLength = 3;
    public const int IntermissionHeal = 20;

    public readonly Tile[] Board = new Tile[Size];
    public readonly List<Enemy> Enemies;
    public int EnemyIndex;
    public int PlayerHp = PlayerMaxHp;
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
        Enemies = new List<Enemy>
        {
            NewEnemy("Tuyul", 40, 5, EnemyAction.Steal, 3),
            NewEnemy("Genderuwo", 70, 7, EnemyAction.Lock, 3),
            NewEnemy("Buto", 110, 8, EnemyAction.Charge, 3),
        };
        for (int i = 0; i < Size; i++) Board[i] = new Tile();
        for (int i = 0; i < Size; i++) Refill(i);
        EnsureVowels();
        PlanNext(Current);
    }

    static Enemy NewEnemy(string name, int hp, int atk, EnemyAction ability, int every) =>
        new Enemy { Name = name, MaxHp = hp, Hp = hp, Attack = atk, Ability = ability, AbilityEvery = every };

    public static int LetterValue(char c) => Values[c - 'a'];

    public static float LengthBonus(int len) =>
        len <= 4 ? 1f + 0.25f * (len - 3) : 1.25f + 0.75f * (len - 4); // 3:1.0 4:1.25 5:2.0 6:2.75 7:3.5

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
        if (HasFireTile(picks)) dmg *= 1.5f;
        return (int)Math.Round(dmg);
    }

    void ClearLastTurn()
    {
        LastPlayerDamage = 0;
        LastPlayerHeal = 0;
        LastIntermissionHeal = 0;
        LastEnemyDamage = 0;
        LastEnemyActed = false;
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
        foreach (var i in picks) if (Board[i].Kind == TileKind.Heal) heal += 10;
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
                PlanNext(Current);
            }
            return true;
        }
        EnemyTurn();
        return true;
    }

    // Reroll every usable tile; costs the turn.
    public void Shuffle()
    {
        if (Won || Lost) return;
        ClearLastTurn();
        Turns++;
        RefillEmpty();
        for (int i = 0; i < Size; i++) if (!Board[i].Locked) Refill(i);
        EnsureVowels();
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
            case EnemyAction.Smash: Hit(e.Attack * 3, $"{e.Name} menghantam keras"); break;
            case EnemyAction.Charge: Log += $" {e.Name} mengumpulkan tenaga!"; break;
            case EnemyAction.Steal:
            {
                var free = Usable();
                if (free.Count > 0) { var t = Board[free[rng.Next(free.Count)]]; t.Empty = true; t.Kind = TileKind.Normal; }
                Log += $" {e.Name} mencuri satu huruf!";
                break;
            }
            case EnemyAction.Lock:
            {
                var free = Usable();
                for (int n = 0; n < 2 && free.Count > 0; n++) { int k = rng.Next(free.Count); Board[free[k]].Locked = true; free.RemoveAt(k); }
                Log += $" {e.Name} mengunci 2 ubin! (kata 5+ huruf membukanya)";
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
