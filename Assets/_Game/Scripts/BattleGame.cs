using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Pilot stage flow (Title -> 3 battles -> Win/Lose) with 2D vector toon UI built from code.
public class BattleGame : MonoBehaviour
{
    const string PrefBestDamage = "GWB_BestDamage";
    const string PrefBestWinTurns = "GWB_BestWinTurns";
    const string TuyulPrefabAssetPath = "Assets/_Game/Prefabs/Tuyul.prefab";

    // Palette locked to style board (2D vector toon, outline #2a1d3a).
    static readonly Color BgTop = Hex(0x1b3a58);
    static readonly Color BgBottom = Hex(0x0f2238);
    static readonly Color NightTop = Hex(0x28204a);
    static readonly Color NightBottom = Hex(0x131026);
    static readonly Color TopBarBg = Hex(0x10263d);
    static readonly Color BarTrack = Hex(0x06121f);
    static readonly Color PanelBg = Hex(0x24496b);
    static readonly Color PanelDark = Hex(0x16314c);
    static readonly Color PanelShadow = Hex(0x0c1f33);
    static readonly Color OutlineDark = Hex(0x2a1d3a);
    static readonly Color Gold = Hex(0xffc94a);
    static readonly Color BannerYellow = Hex(0xffcf4a);
    static readonly Color DamageYellow = Hex(0xffe14a);
    static readonly Color DamageOutline = Hex(0x7a1a1a);
    static readonly Color FormulaBlue = Hex(0xa9d4ff);
    static readonly Color HeroHpText = Hex(0x8af0a0);
    static readonly Color HeroHpFill = Hex(0x52d46e);
    static readonly Color EnemyHpText = Hex(0xff9a9a);
    static readonly Color EnemyHpFill = Hex(0xef5b5b);
    static readonly Color TileCream = Hex(0xfff4d8);
    static readonly Color TileShadow = Hex(0xb8874a);
    static readonly Color TilePicked = Hex(0xffe066);
    static readonly Color TileFireShadow = Hex(0xb8401a);
    static readonly Color TileHealShadow = Hex(0x28853e);
    static readonly Color TileLocked = Hex(0x4c5d72);
    static readonly Color TileLockedShadow = Hex(0x263140);
    static readonly Color Ink = Hex(0x3a2414);
    static readonly Color ValueInk = Hex(0x8a5a2a);
    static readonly Color ShuffleBtn = Hex(0x8c5bd6);
    static readonly Color ShuffleShadow = Hex(0x3e2276);
    static readonly Color AttackBtn = Hex(0x49c964);
    static readonly Color AttackShadow = Hex(0x1a6a2c);
    static readonly Color DangerBtn = Hex(0xc84343);
    static readonly Color DangerShadow = Hex(0x6e1e1e);
    static readonly Color SkyTop = Hex(0x5fb8f0);
    static readonly Color SkyMid = Hex(0xb8e4ff);
    static readonly Color SkyBottom = Hex(0xffe2b4);

    static readonly Color[] EnemyTints = { Color.white, Hex(0x9b7bc4), Hex(0xe67c66) };
    static readonly float[] EnemyScales = { 1.0f, 1.18f, 1.32f };
    static readonly string[] EnemyAttackNames = { "Cakar", "Pukul", "Hantam" };

    [SerializeField] GameObject enemyPrefab;

    HashSet<string> dictionary;
    Battle battle;
    readonly List<int> picks = new List<int>();
    bool busy;
    int screenState; // 0 = Title, 1 = Battle, 2 = Result

    Font fontBold, fontRegular;
    Sprite circle, square, rounded, roundedGrad, bgGradSprite, nightGradSprite, skyGradSprite, titleSkySprite;
    Sprite tileFireSprite, tileHealSprite, mtnSprite, treeCrownSprite, starSprite, moonSprite, sunburstSprite, pathSprite;

    RectTransform safeRoot, arenaRect, heroRoot, heroBody, titleHeroBody, enemySlot, reactionBubble, bannerRect, wordRowRect;
    GameObject titlePanel, battlePanel, resultPanel, pausePanel;
    GameObject winVisuals, loseVisuals, loseTipsBox;
    Image resultBackdrop, playerBarFill, enemyBarFill, flashOverlay, intentPanelBg;
    Text playerHpLabel, stageLabel, enemyHpLabel, intentNameText, intentAtkText, intentTelegraphText;
    Text wordDisplayText, formulaText, damagePreviewText, logText, reactionText, bannerText;
    Text titleRecordText, resultTitleText, resultSubText, resultStatsLeft, resultStatsRight, resultRecordText, resultRetryLabel, loseTipText;
    Button undoButton, attackButton, shuffleButton;
    CanvasGroup attackGroup;

    readonly Button[] tiles = new Button[Battle.Size];
    readonly Image[] tileFaces = new Image[Battle.Size];
    readonly Image[] tileDepths = new Image[Battle.Size];
    readonly Text[] tileLetters = new Text[Battle.Size];
    readonly Text[] tileValues = new Text[Battle.Size];
    readonly Text[] tileBadges = new Text[Battle.Size];
    readonly CanvasGroup[] tileGroups = new CanvasGroup[Battle.Size];
    readonly Vector2[] tileHomePos = new Vector2[Battle.Size];

    // Off-screen RenderTexture studio for Tuyul.prefab so 2D cutout sprites integrate cleanly into uGUI.
    Camera enemyCam;
    RenderTexture enemyRt;
    GameObject enemyStageRoot;
    TuyulRig enemyRig;
    RectTransform enemyFallbackBody;

    float playerFill = 1f, enemyFill = 1f;
    float heroLungeT = -1f, heroHurtT = -1f;
    Vector2 heroBasePos;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<BattleGame>() == null)
            new GameObject("BattleGame").AddComponent<BattleGame>();
    }

    void Start()
    {
        LoadDictionaryOnce();
        SelfCheck();
        BuildAssets();
        BuildEnemyStudio();
        BuildUi();
        ShowTitle();
    }

    void OnDestroy()
    {
        if (enemyRt != null)
        {
            enemyRt.Release();
            Destroy(enemyRt);
        }
        if (enemyStageRoot != null) Destroy(enemyStageRoot);
    }

    void LoadDictionaryOnce()
    {
        if (dictionary != null) return;
        var text = Resources.Load<TextAsset>("kata");
        dictionary = new HashSet<string>();
        if (text == null) { Debug.LogError("Resources/kata.txt tidak ditemukan."); return; }
        foreach (var line in text.text.Split('\n'))
        {
            var w = line.Trim();
            if (w.Length > 0) dictionary.Add(w);
        }
    }

    void SelfCheck()
    {
        Debug.Assert(dictionary.Contains("makan") && dictionary.Contains("dimakan") && !dictionary.Contains("xyz"), "Kamus tidak termuat dengan benar");
        Debug.Assert(!dictionary.Contains("bangsat"), "Kata kasar masih ada di kamus");
        Debug.Assert(Battle.LengthBonus(3) == 1f && Battle.LengthBonus(5) == 2f && Battle.LengthBonus(7) == 3.5f, "Bonus panjang kata salah");
        Debug.Assert(Battle.LetterValue('a') == 1 && Battle.LetterValue('q') == 5, "Nilai huruf salah");

        var b = new Battle(dictionary, 1);
        int hp = b.Enemies[0].Hp;
        Debug.Assert(Battle.TurnsUntilAbility(b.Current) == 2, "Hitungan giliran jurus awal salah");
        for (int i = 0; i < 4; i++) b.Shuffle();
        Debug.Assert(b.PlayerHp == Battle.PlayerMaxHp - 3 * b.Enemies[0].Attack && b.Enemies[0].Hp == hp, "Giliran musuh salah: HP " + b.PlayerHp);
        Debug.Assert(b.Turns == 4 && b.WordsPlayed == 0, "Statistik giliran salah");

        var b2 = new Battle(dictionary, 2);
        b2.Board[0].Letter = 'm'; b2.Board[1].Letter = 'a'; b2.Board[2].Letter = 'k'; b2.Board[3].Letter = 'a'; b2.Board[4].Letter = 'n';
        b2.PlayerHp = 70;
        b2.Current.Hp = 5;
        bool ok = b2.Submit(new List<int> { 0, 1, 2, 3, 4 });
        Debug.Assert(ok && b2.WordsPlayed == 1 && b2.LongestWord == "MAKAN" && b2.BestHit > 0 && b2.TotalDamage == b2.BestHit, "Statistik Submit salah");
        Debug.Assert(b2.EnemyIndex == 1 && b2.PlayerHp == 70 + Battle.IntermissionHeal, "Sembuh antar pertarungan salah");

        Debug.Log($"Prototipe siap: {dictionary.Count} kata dimuat, cek aturan dan statistik lulus.");
    }

    public void ShowTitle()
    {
        StopAllCoroutines();
        busy = false;
        screenState = 0;
        titlePanel.SetActive(true);
        battlePanel.SetActive(false);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        if (enemyCam != null) enemyCam.enabled = true;
        ApplyEnemyAppearance(0);
        UpdateTitleRecord();
    }

    public void StartStage()
    {
        StopAllCoroutines();
        busy = false;
        screenState = 1;
        titlePanel.SetActive(false);
        battlePanel.SetActive(true);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        if (enemyCam != null) enemyCam.enabled = true;

        battle = new Battle(dictionary, System.Environment.TickCount);
        picks.Clear();
        playerFill = 1f;
        enemyFill = 1f;
        bannerRect.gameObject.SetActive(false);
        reactionBubble.gameObject.SetActive(false);

        ApplyEnemyAppearance(0);
        RefreshBattleUi();
        for (int i = 0; i < Battle.Size; i++)
            StartCoroutine(DropBounceTile(i, i * 0.018f));
    }

    void ShowResult(bool won)
    {
        screenState = 2;
        busy = false;
        pausePanel.SetActive(false);
        if (enemyCam != null) enemyCam.enabled = false;

        bool newRecord = SaveRecords(won);
        resultPanel.SetActive(true);
        winVisuals.SetActive(won);
        loseVisuals.SetActive(!won);
        loseTipsBox.SetActive(!won);
        resultBackdrop.sprite = won ? bgGradSprite : nightGradSprite;
        resultBackdrop.color = Color.white;

        if (won)
        {
            resultTitleText.text = "MENANG!";
            resultTitleText.color = OutlineDark;
            resultSubText.text = "Bab 1 Jawa selesai! Semua makhluk folklor takluk.";
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, 345f);
            resultRetryLabel.text = "Main lagi";
        }
        else
        {
            string enemyName = battle.Current != null ? battle.Current.Name : "Musuh";
            int stageNum = Mathf.Min(battle.EnemyIndex + 1, battle.Enemies.Count);
            resultTitleText.text = "Yah, kalah...";
            resultTitleText.color = EnemyHpText;
            int remHp = battle.Current != null ? Mathf.Max(0, battle.Current.Hp) : 0;
            resultSubText.text = $"{enemyName} ({stageNum}/3) tinggal {remHp} HP lagi!";
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, 525f);
            loseTipText.text = TipForEnemy(battle.EnemyIndex);
            resultRetryLabel.text = "Coba lagi";
        }

        string longest = string.IsNullOrEmpty(battle.LongestWord) ? "-" : battle.LongestWord;
        resultStatsLeft.text = "Jumlah kata\nKata terpanjang\nDamage terbesar\nTotal damage\nJumlah giliran";
        resultStatsRight.text = $"{battle.WordsPlayed}\n{longest}\n{battle.BestHit}\n{battle.TotalDamage}\n{battle.Turns}";

        int bestDmg = PlayerPrefs.GetInt(PrefBestDamage, 0);
        int bestTurns = PlayerPrefs.GetInt(PrefBestWinTurns, 0);
        string tag = newRecord ? "REKOR BARU!  " : "";
        string turnPart = bestTurns > 0 ? $"  |  Tercepat: {bestTurns} giliran" : "";
        resultRecordText.text = $"{tag}Rekor: {bestDmg} damage{turnPart}";
    }

    static string TipForEnemy(int enemyIdx) => enemyIdx switch
    {
        0 => "Saat muncul \"Curi huruf\", pakai huruf langka dulu sebelum dicuri Tuyul.",
        1 => "Susun kata 5 huruf atau lebih untuk langsung membuka ubin yang dikunci Genderuwo.",
        _ => "Buto mengumpulkan tenaga sebelum menghantam 24 HP. Simpan ubin api atau sembuh untuk membalas!"
    };

    bool SaveRecords(bool won)
    {
        bool improved = false;
        int prevDmg = PlayerPrefs.GetInt(PrefBestDamage, 0);
        if (battle.TotalDamage > prevDmg)
        {
            PlayerPrefs.SetInt(PrefBestDamage, battle.TotalDamage);
            improved = true;
        }
        if (won && battle.Turns > 0)
        {
            int prevTurns = PlayerPrefs.GetInt(PrefBestWinTurns, 0);
            if (prevTurns == 0 || battle.Turns < prevTurns)
            {
                PlayerPrefs.SetInt(PrefBestWinTurns, battle.Turns);
                improved = true;
            }
        }
        if (improved) PlayerPrefs.Save();
        return improved;
    }

    void UpdateTitleRecord()
    {
        int bestDmg = PlayerPrefs.GetInt(PrefBestDamage, 0);
        int bestTurns = PlayerPrefs.GetInt(PrefBestWinTurns, 0);
        if (bestDmg <= 0)
        {
            titleRecordText.text = "Bab 1: Jawa  ·  3 Pertarungan (Belum ada rekor)";
            return;
        }
        string winInfo = bestTurns > 0 ? $"  |  Tercepat: {bestTurns} giliran" : "";
        titleRecordText.text = $"Skor terbaik: {bestDmg} damage{winInfo}";
    }

    void OnTile(int i)
    {
        if (busy || battle == null || battle.Won || battle.Lost) return;
        int existing = picks.IndexOf(i);
        if (existing >= 0)
        {
            picks.RemoveAt(existing);
            StartCoroutine(Pop(tiles[i].transform, 0.92f));
            RefreshBattleUi();
            return;
        }
        if (!battle.CanPick(i)) return;
        picks.Add(i);
        StartCoroutine(Pop(tiles[i].transform, 1.12f));
        RefreshBattleUi();
    }

    void OnUndo()
    {
        if (busy || picks.Count == 0) return;
        picks.RemoveAt(picks.Count - 1);
        RefreshBattleUi();
    }

    void OnAttack()
    {
        if (busy || battle == null || battle.Won || battle.Lost) return;

        var usedIndices = new List<int>(picks);
        var usedLetters = new List<char>(picks.Count);
        for (int i = 0; i < picks.Count; i++) usedLetters.Add(char.ToUpper(battle.Board[picks[i]].Letter));

        if (!battle.Submit(picks))
        {
            StartCoroutine(Shake(wordRowRect, 14f, 0.25f));
            logText.text = battle.Log;
            return;
        }

        picks.Clear();
        StartCoroutine(ResolveAttackRoutine(usedIndices, usedLetters));
    }

    void OnShuffle()
    {
        if (busy || battle == null || battle.Won || battle.Lost) return;
        picks.Clear();
        battle.Shuffle();
        StartCoroutine(ResolveShuffleRoutine());
    }

    void TogglePause(bool open)
    {
        if (screenState != 1) return;
        pausePanel.SetActive(open);
    }

    IEnumerator ResolveAttackRoutine(List<int> usedIndices, List<char> usedLetters)
    {
        busy = true;
        SetControlsInteractable(false);

        int dealt = battle.LastPlayerDamage;
        int heal = battle.LastPlayerHeal;
        int interHeal = battle.LastIntermissionHeal;
        string defeated = battle.LastDefeatedEnemyName;
        bool enemyActed = battle.LastEnemyActed;
        int enemyDmg = battle.LastEnemyDamage;

        heroLungeT = 0f;
        if (usedLetters.Count >= 5)
            StartCoroutine(ShowReaction(usedLetters.Count >= 6 ? "Luar biasa!" : "Mantap!"));

        for (int i = 0; i < usedIndices.Count; i++)
            StartCoroutine(FlyLetter(usedLetters[i], tiles[usedIndices[i]].GetComponent<RectTransform>(), i * 0.045f));

        yield return new WaitForSeconds(0.26f);

        if (enemyRig != null) enemyRig.Hit();
        StartCoroutine(Shake(enemySlot, 12f + Mathf.Min(dealt, 20), 0.3f));
        SpawnSparks(enemySlot.anchoredPosition);
        StartCoroutine(FloatDamage("-" + dealt, DamageYellow, DamageOutline, enemySlot, 68 + Mathf.Min(dealt, 24)));

        if (heal > 0)
            StartCoroutine(FloatDamage("+" + heal, HeroHpText, OutlineDark, heroRoot, 50));

        RefreshBattleUi();
        foreach (int idx in usedIndices)
            StartCoroutine(DropBounceTile(idx, 0.04f));

        if (!string.IsNullOrEmpty(defeated))
        {
            string msg = interHeal > 0 ? $"{defeated} kalah! (+{interHeal} HP)" : $"{defeated} kalah!";
            bannerText.text = msg;
            bannerRect.gameObject.SetActive(true);
            StartCoroutine(Pop(bannerRect, 1.15f));

            if (interHeal > 0)
                StartCoroutine(FloatDamage("+" + interHeal, HeroHpText, OutlineDark, heroRoot, 52));

            yield return new WaitForSeconds(1.0f);
            bannerRect.gameObject.SetActive(false);

            if (battle.Won)
            {
                ShowResult(true);
                yield break;
            }

            enemyFill = 1f;
            ApplyEnemyAppearance(battle.EnemyIndex);
            RefreshBattleUi();
            yield return StartCoroutine(SlideInEnemy());
            busy = false;
            SetControlsInteractable(true);
            yield break;
        }

        if (enemyActed)
        {
            yield return new WaitForSeconds(0.28f);
            yield return StartCoroutine(PlayEnemyActionRoutine(enemyDmg));
        }

        if (battle.Lost)
        {
            yield return new WaitForSeconds(0.55f);
            ShowResult(false);
            yield break;
        }

        busy = false;
        SetControlsInteractable(true);
    }

    IEnumerator ResolveShuffleRoutine()
    {
        busy = true;
        SetControlsInteractable(false);
        RefreshBattleUi();

        for (int i = 0; i < Battle.Size; i++)
            if (!battle.Board[i].Locked && !battle.Board[i].Empty)
                StartCoroutine(DropBounceTile(i, i * 0.015f));

        yield return new WaitForSeconds(0.25f);

        if (battle.LastEnemyActed)
            yield return StartCoroutine(PlayEnemyActionRoutine(battle.LastEnemyDamage));

        if (battle.Lost)
        {
            yield return new WaitForSeconds(0.55f);
            ShowResult(false);
            yield break;
        }

        busy = false;
        SetControlsInteractable(true);
    }

    IEnumerator PlayEnemyActionRoutine(int enemyDmg)
    {
        if (enemyRig != null) enemyRig.Attack();
        yield return new WaitForSeconds(0.18f);

        if (enemyDmg > 0)
        {
            heroHurtT = 0f;
            StartCoroutine(Shake(arenaRect, 10f + Mathf.Min(enemyDmg, 18), 0.28f));
            StartCoroutine(FlashRed());
            StartCoroutine(FloatDamage("-" + enemyDmg, EnemyHpText, DamageOutline, heroRoot, 58));
        }

        RefreshBattleUi();
        yield return new WaitForSeconds(0.22f);
    }

    void RefreshBattleUi()
    {
        if (battle == null) return;
        var e = battle.Current;

        playerHpLabel.text = $"KAMU {battle.PlayerHp}/{Battle.PlayerMaxHp}";
        int stageNum = Mathf.Min(battle.EnemyIndex + 1, battle.Enemies.Count);
        stageLabel.text = $"BAB 1 JAWA\n{stageNum} / {battle.Enemies.Count}";

        if (e != null)
        {
            int shownHp = Mathf.Max(0, e.Hp);
            enemyHpLabel.text = $"{e.Name.ToUpper()} {shownHp}/{e.MaxHp}";
            intentNameText.text = e.Name.ToUpper();
            string atkName = EnemyAttackNames[battle.EnemyIndex % EnemyAttackNames.Length];
            intentAtkText.text = $"{atkName} {e.Attack}";
            UpdateTelegraphLabel(e);
        }

        for (int i = 0; i < Battle.Size; i++)
        {
            var t = battle.Board[i];
            int pickOrder = picks.IndexOf(i);
            bool picked = pickOrder >= 0;

            Sprite faceSprite = roundedGrad;
            Color face = TileCream;
            Color depth = TileShadow;
            if (t.Locked)
            {
                face = TileLocked;
                depth = TileLockedShadow;
            }
            else if (picked)
            {
                face = TilePicked;
                depth = TileShadow;
            }
            else if (t.Kind == TileKind.Fire)
            {
                faceSprite = tileFireSprite;
                face = Color.white;
                depth = TileFireShadow;
            }
            else if (t.Kind == TileKind.Heal)
            {
                faceSprite = tileHealSprite;
                face = Color.white;
                depth = TileHealShadow;
            }

            tileFaces[i].sprite = faceSprite;
            tileFaces[i].type = faceSprite == roundedGrad ? Image.Type.Sliced : Image.Type.Simple;
            tileFaces[i].color = face;
            tileDepths[i].color = depth;
            tileGroups[i].alpha = t.Empty ? 0.22f : 1f;
            tileLetters[i].text = t.Empty ? "" : t.Locked ? "X" : char.ToUpper(t.Letter).ToString();
            tileLetters[i].color = t.Locked ? Color.white : Ink;
            tileValues[i].text = t.Empty || t.Locked ? "" : Battle.LetterValue(t.Letter).ToString();
            tileValues[i].color = t.Kind == TileKind.Fire ? Ink : ValueInk;

            if (picked) { tileBadges[i].text = (pickOrder + 1).ToString(); tileBadges[i].color = Ink; }
            else if (t.Kind == TileKind.Fire && !t.Empty && !t.Locked) { tileBadges[i].text = "API"; tileBadges[i].color = DamageOutline; }
            else if (t.Kind == TileKind.Heal && !t.Empty && !t.Locked) { tileBadges[i].text = "+10"; tileBadges[i].color = AttackShadow; }
            else { tileBadges[i].text = ""; }
        }

        string rawWord = battle.WordOf(picks);
        string wordUpper = rawWord.ToUpper();
        bool valid = picks.Count >= Battle.MinWordLength && dictionary.Contains(rawWord);

        if (picks.Count == 0)
        {
            wordDisplayText.text = "Ketuk huruf untuk menyusun kata";
            wordDisplayText.fontSize = 34;
            wordDisplayText.color = new Color(1f, 1f, 1f, 0.55f);
            formulaText.text = "";
            damagePreviewText.text = "";
        }
        else
        {
            wordDisplayText.text = wordUpper;
            wordDisplayText.fontSize = wordUpper.Length > 8 ? 46 : 60;
            wordDisplayText.color = valid ? Color.white : new Color(1f, 1f, 1f, 0.72f);

            if (valid)
            {
                int baseSum = battle.BaseLetterSum(picks);
                float lenMult = Battle.LengthBonus(picks.Count);
                bool fire = battle.HasFireTile(picks);
                formulaText.text = fire ? $"{baseSum} x{lenMult:0.##} x1.5 =" : $"{baseSum} x{lenMult:0.##} =";
                damagePreviewText.text = battle.Damage(picks).ToString();
            }
            else
            {
                formulaText.text = picks.Count < Battle.MinWordLength ? $"min {Battle.MinWordLength} huruf" : "belum valid";
                damagePreviewText.text = "";
            }
        }

        undoButton.gameObject.SetActive(picks.Count > 0);
        attackGroup.alpha = valid ? 1f : 0.5f;
        logText.text = battle.Log;
    }

    void UpdateTelegraphLabel(Enemy e)
    {
        int rem = Battle.TurnsUntilAbility(e);
        if (e.Next == EnemyAction.Smash)
        {
            intentTelegraphText.text = $"AWAS: Hantam {e.Attack * 3}!";
            intentTelegraphText.color = EnemyHpText;
            intentPanelBg.color = Hex(0x4b2436);
            return;
        }

        intentPanelBg.color = PanelBg;
        intentTelegraphText.color = Gold;
        string abilityLabel = e.Ability switch
        {
            EnemyAction.Steal => "Curi huruf",
            EnemyAction.Lock => "Kunci 2 ubin",
            EnemyAction.Charge => "Kumpul tenaga",
            _ => "Jurus"
        };
        intentTelegraphText.text = rem == 0 ? $"Berikutnya: {abilityLabel}!" : $"{abilityLabel} dalam {rem}";
    }

    void SetControlsInteractable(bool enabled)
    {
        for (int i = 0; i < Battle.Size; i++) tiles[i].interactable = enabled;
        attackButton.interactable = enabled;
        shuffleButton.interactable = enabled;
        undoButton.interactable = enabled;
    }

    void Update()
    {
        ApplySafeAreaIfNeeded();
        HandleBackButton();

        float breath = Mathf.Sin(Time.time * 3.6f);
        if (screenState == 0 && titleHeroBody != null)
        {
            titleHeroBody.localScale = new Vector3(1f + breath * 0.025f, 1f - breath * 0.03f, 1f);
            return;
        }

        if (screenState != 1 || battle == null) return;

        var e = battle.Current;
        float targetPlayer = battle.PlayerHp / (float)Battle.PlayerMaxHp;
        float targetEnemy = e == null ? 0f : Mathf.Max(0, e.Hp) / (float)e.MaxHp;
        playerFill = Mathf.MoveTowards(playerFill, targetPlayer, Time.deltaTime * 2.2f);
        enemyFill = Mathf.MoveTowards(enemyFill, targetEnemy, Time.deltaTime * 2.2f);
        playerBarFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(playerFill), 1f);
        enemyBarFill.rectTransform.anchorMin = new Vector2(1f - Mathf.Clamp01(enemyFill), 0f);

        if (heroBody != null)
        {
            heroBody.localScale = new Vector3(1f + breath * 0.025f, 1f - breath * 0.03f, 1f);

            Vector2 offset = Vector2.zero;
            float rotZ = 0f;
            if (heroLungeT >= 0f)
            {
                heroLungeT += Time.deltaTime;
                float a = heroLungeT / 0.36f;
                if (a < 0.28f)
                {
                    float k = a / 0.28f;
                    offset.x = Mathf.Lerp(0f, -22f, k);
                    rotZ = Mathf.Lerp(0f, 6f, k);
                }
                else if (a < 1f)
                {
                    float k = (a - 0.28f) / 0.72f;
                    float arc = Mathf.Sin(k * Mathf.PI);
                    offset.x = arc * 88f;
                    rotZ = -arc * 8f;
                }
                else heroLungeT = -1f;
            }
            if (heroHurtT >= 0f)
            {
                heroHurtT += Time.deltaTime;
                float k = Mathf.Clamp01(1f - heroHurtT / 0.3f);
                offset.x += Mathf.Sin(heroHurtT * 65f) * 14f * k;
                if (heroHurtT > 0.3f) heroHurtT = -1f;
            }
            heroRoot.anchoredPosition = heroBasePos + offset;
            heroBody.localRotation = Quaternion.Euler(0f, 0f, rotZ);
        }

        if (e != null && intentTelegraphText != null)
        {
            bool urgent = Battle.TurnsUntilAbility(e) <= 1;
            float s = urgent ? 1f + 0.045f * Mathf.Sin(Time.time * 6f) : 1f;
            intentTelegraphText.rectTransform.localScale = new Vector3(s, s, 1f);
        }
    }

    void HandleBackButton()
    {
        bool backPressed = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) backPressed = true;
#else
        if (Input.GetKeyDown(KeyCode.Escape)) backPressed = true;
#endif
        if (!backPressed) return;

        if (screenState == 1)
        {
            if (pausePanel.activeSelf) TogglePause(false);
            else ShowTitle();
        }
        else if (screenState == 2)
        {
            ShowTitle();
        }
        else
        {
            Application.Quit();
        }
    }

    void BuildEnemyStudio()
    {
        if (enemyPrefab == null)
        {
#if UNITY_EDITOR
            enemyPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(TuyulPrefabAssetPath);
#endif
        }

        enemyStageRoot = new GameObject("EnemyStudio");
        enemyStageRoot.transform.position = new Vector3(1000f, 1000f, 0f);

        enemyRt = new RenderTexture(320, 320, 16, RenderTextureFormat.ARGB32)
        {
            antiAliasing = 2,
            filterMode = FilterMode.Bilinear
        };
        enemyRt.Create();

        var camGo = new GameObject("EnemyCam", typeof(Camera));
        camGo.transform.SetParent(enemyStageRoot.transform, false);
        camGo.transform.localPosition = new Vector3(-0.35f, 2.5f, -10f);
        enemyCam = camGo.GetComponent<Camera>();
        enemyCam.orthographic = true;
        enemyCam.orthographicSize = 3.55f;
        enemyCam.nearClipPlane = 0.1f;
        enemyCam.farClipPlane = 25f;
        enemyCam.clearFlags = CameraClearFlags.SolidColor;
        enemyCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
        enemyCam.targetTexture = enemyRt;
        enemyCam.depth = -50f;
        enemyCam.enabled = false;

        if (enemyPrefab != null)
        {
            var inst = Instantiate(enemyPrefab, enemyStageRoot.transform);
            inst.name = "ActiveEnemy";
            inst.transform.localPosition = Vector3.zero;
            enemyRig = inst.GetComponent<TuyulRig>();
            if (enemyRig != null) enemyRig.SetBasePosition(Vector3.zero);
        }
        else
        {
            Debug.LogWarning("Tuyul.prefab tidak terpasang di BattleGame; memakai placeholder musuh.");
        }
    }

    void ApplyEnemyAppearance(int idx)
    {
        int clamped = idx % EnemyTints.Length;
        Color tint = EnemyTints[clamped];
        float scale = EnemyScales[clamped];

        if (enemyRig != null)
        {
            enemyRig.transform.localScale = Vector3.one * scale;
            enemyRig.SetBaseTint(tint);
            enemyRig.ResetPose();
        }
        if (enemyFallbackBody != null)
        {
            enemyFallbackBody.GetComponent<Image>().color = tint;
            enemyFallbackBody.localScale = Vector3.one * scale;
        }
    }

    IEnumerator Pop(Transform t, float peak)
    {
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.14f)
        {
            float s = 1f + (peak - 1f) * Mathf.Sin(k * Mathf.PI);
            t.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    IEnumerator DropBounceTile(int i, float delay)
    {
        var rt = tiles[i].GetComponent<RectTransform>();
        Vector2 target = tileHomePos[i];
        rt.anchoredPosition = target + new Vector2(0f, 70f);
        rt.localScale = Vector3.one * 0.85f;
        if (delay > 0f) yield return new WaitForSeconds(delay);

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.24f)
        {
            float ease = EaseOutBack(Mathf.Clamp01(k));
            rt.anchoredPosition = Vector2.LerpUnclamped(target + new Vector2(0f, 70f), target, ease);
            float s = Mathf.LerpUnclamped(0.85f, 1f, ease);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        rt.anchoredPosition = target;
        rt.localScale = Vector3.one;
    }

    IEnumerator FlyLetter(char letter, RectTransform fromTile, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        var chip = PanelGrad(safeRoot, TileCream, 16f);
        chip.raycastTarget = false;
        var sh = chip.gameObject.AddComponent<Shadow>();
        sh.effectColor = TileShadow;
        sh.effectDistance = new Vector2(0f, -6f);
        var rt = chip.rectTransform;
        rt.sizeDelta = new Vector2(84f, 84f);
        var txt = MakeText(rt, letter.ToString(), 48, Ink, true);
        Stretch(txt.rectTransform);

        Vector3 startWorld = fromTile.position;
        Vector3 endWorld = enemySlot.position + new Vector3(0f, 30f, 0f);
        Vector3 midWorld = (startWorld + endWorld) * 0.5f + new Vector3(0f, 120f, 0f);

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.24f)
        {
            float t = Mathf.Clamp01(k);
            Vector3 p1 = Vector3.Lerp(startWorld, midWorld, t);
            Vector3 p2 = Vector3.Lerp(midWorld, endWorld, t);
            rt.position = Vector3.Lerp(p1, p2, t);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-16f, 22f, t));
            float s = Mathf.Lerp(1.05f, 0.45f, t * t);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        Destroy(chip.gameObject);
    }

    void SpawnSparks(Vector2 center)
    {
        Vector2[] dirs = { new Vector2(-90, 95), new Vector2(85, 105), new Vector2(115, -10), new Vector2(-105, -20), new Vector2(0, 120) };
        Color[] cols = { DamageYellow, Color.white, Hex(0xff9a5a), DamageYellow, Color.white };
        for (int i = 0; i < dirs.Length; i++)
            StartCoroutine(SparkRoutine(center, dirs[i], cols[i]));
    }

    IEnumerator SparkRoutine(Vector2 start, Vector2 delta, Color col)
    {
        var img = MakeImage(arenaRect, circle, col);
        img.raycastTarget = false;
        var rt = img.rectTransform;
        Place(rt, start.x, start.y + 40f, 22f, 22f);
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.32f)
        {
            float t = Mathf.Clamp01(k);
            rt.anchoredPosition = start + new Vector2(0f, 40f) + delta * (1f - (1f - t) * (1f - t));
            float s = Mathf.Lerp(1f, 0.15f, t);
            rt.localScale = new Vector3(s, s, 1f);
            img.color = new Color(col.r, col.g, col.b, 1f - t);
            yield return null;
        }
        Destroy(img.gameObject);
    }

    IEnumerator ShowReaction(string msg)
    {
        reactionText.text = msg;
        reactionBubble.gameObject.SetActive(true);
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.18f)
        {
            float s = EaseOutBack(Mathf.Clamp01(k));
            reactionBubble.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        reactionBubble.localScale = Vector3.one;
        yield return new WaitForSeconds(0.65f);
        reactionBubble.gameObject.SetActive(false);
    }

    IEnumerator SlideInEnemy()
    {
        Vector2 home = new Vector2(280f, -40f);
        Vector2 start = home + new Vector2(360f, 0f);
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.32f)
        {
            float t = EaseOutBack(Mathf.Clamp01(k));
            enemySlot.anchoredPosition = Vector2.LerpUnclamped(start, home, t);
            yield return null;
        }
        enemySlot.anchoredPosition = home;
    }

    IEnumerator Shake(RectTransform rt, float strength, float duration)
    {
        Vector2 home = rt.anchoredPosition;
        for (float k = 0f; k < 1f; k += Time.deltaTime / duration)
        {
            rt.anchoredPosition = home + Random.insideUnitCircle * strength * (1f - k);
            yield return null;
        }
        rt.anchoredPosition = home;
    }

    IEnumerator FlashRed()
    {
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.3f)
        {
            flashOverlay.color = new Color(1f, 0.2f, 0.2f, 0.28f * (1f - k));
            yield return null;
        }
        flashOverlay.color = Color.clear;
    }

    IEnumerator FloatDamage(string label, Color fillCol, Color outlineCol, RectTransform anchor, int fontSize)
    {
        var txt = MakeText(arenaRect, label, fontSize, fillCol, true);
        var ol = txt.gameObject.AddComponent<Outline>();
        ol.effectColor = outlineCol;
        ol.effectDistance = new Vector2(3.5f, -3.5f);
        var rt = txt.rectTransform;
        rt.sizeDelta = new Vector2(280f, 120f);
        Vector2 start = anchor.anchoredPosition + new Vector2(0f, 130f);
        rt.anchoredPosition = start;

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.72f)
        {
            float t = Mathf.Clamp01(k);
            float pop = t < 0.2f ? Mathf.Lerp(0.5f, 1.32f, t / 0.2f) : Mathf.Lerp(1.32f, 1f, (t - 0.2f) / 0.8f);
            rt.localScale = new Vector3(pop, pop, 1f);
            rt.anchoredPosition = start + new Vector2(0f, 110f * t);
            float alpha = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
            txt.color = new Color(fillCol.r, fillCol.g, fillCol.b, alpha);
            yield return null;
        }
        Destroy(txt.gameObject);
    }

    static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    void BuildAssets()
    {
        var fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontBold = Resources.Load<Font>("Fonts/Baloo2-ExtraBold") ?? fallback;
        fontRegular = Resources.Load<Font>("Fonts/Baloo2-SemiBold") ?? fontBold;

        circle = MakeCircle(96);
        square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        rounded = MakeRounded(96, 32, false);
        roundedGrad = MakeRounded(96, 32, true);
        bgGradSprite = MakeGradient(BgTop, BgBottom);
        nightGradSprite = MakeGradient(NightTop, NightBottom);
        skyGradSprite = MakeThreeStopGradient(SkyTop, SkyMid, SkyBottom);
        titleSkySprite = MakeThreeStopGradient(SkyTop, Hex(0xaadfff), Hex(0xd8f0ff));
        tileFireSprite = MakeRadialRounded(96, 22, Hex(0xffe08a), Hex(0xff6a2a));
        tileHealSprite = MakeRadialRounded(96, 22, Hex(0xc6ffbe), Hex(0x36b856));
        mtnSprite = MakeMountainSprite(192, 128);
        treeCrownSprite = MakeTreeCrownSprite(128);
        starSprite = MakeStarSprite(96);
        moonSprite = MakeMoonSprite(96);
        sunburstSprite = MakeSunburstSprite(256);
        pathSprite = MakeTrapezoidSprite(128, 128, 0.56f, 1.0f);
    }

    void BuildUi()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        var canvasGo = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        var fullBg = MakeImage(canvasGo.transform, bgGradSprite, Color.white);
        fullBg.raycastTarget = false;
        Stretch(fullBg.rectTransform);

        safeRoot = new GameObject("SafeAreaRoot", typeof(RectTransform)).GetComponent<RectTransform>();
        safeRoot.SetParent(canvasGo.transform, false);
        Stretch(safeRoot);
        ApplySafeAreaIfNeeded();

        BuildTitlePanel();
        BuildBattlePanel();
        BuildResultPanel();
        BuildPausePanel();

        flashOverlay = MakeImage(canvasGo.transform, square, Color.clear);
        flashOverlay.raycastTarget = false;
        Stretch(flashOverlay.rectTransform);
    }

    void ApplySafeAreaIfNeeded()
    {
        if (safeRoot == null) return;
        var sa = Screen.safeArea;
        var sz = new Vector2Int(Screen.width, Screen.height);
        if (sa == lastSafeArea && sz == lastScreenSize) return;
        lastSafeArea = sa;
        lastScreenSize = sz;

        if (sz.x <= 0 || sz.y <= 0) return;
        safeRoot.anchorMin = new Vector2(sa.x / sz.x, sa.y / sz.y);
        safeRoot.anchorMax = new Vector2((sa.x + sa.width) / sz.x, (sa.y + sa.height) / sz.y);
        safeRoot.offsetMin = Vector2.zero;
        safeRoot.offsetMax = Vector2.zero;
    }

    void BuildTitlePanel()
    {
        titlePanel = new GameObject("TitlePanel", typeof(RectTransform), typeof(RectMask2D));
        titlePanel.transform.SetParent(safeRoot, false);
        Stretch(titlePanel.GetComponent<RectTransform>());

        // Full daytime sky matching Page 3 style board.
        var sky = MakeImage(titlePanel.transform, titleSkySprite, Color.white);
        sky.raycastTarget = false;
        Stretch(sky.rectTransform);

        var sunHalo = MakeImage(titlePanel.transform, circle, new Color(1f, 0.96f, 0.81f, 0.42f));
        sunHalo.raycastTarget = false;
        Place(sunHalo.rectTransform, 280f, 680f, 340f, 340f);
        var sun = MakeImage(titlePanel.transform, circle, Hex(0xfff6cf));
        sun.raycastTarget = false;
        Place(sun.rectTransform, 280f, 680f, 190f, 190f);

        MakeCloud(titlePanel.transform, -330f, 750f, 1.35f);
        MakeCloud(titlePanel.transform, 355f, 435f, 0.95f);

        // Distant mountain behind candi.
        var mtn = MakeImage(titlePanel.transform, mtnSprite, Color.white);
        mtn.raycastTarget = false;
        Place(mtn.rectTransform, -20f, -70f, 940f, 560f);

        // Rolling green hills + dark navy ground floor at bottom.
        var hillL = MakeImage(titlePanel.transform, circle, Hex(0x74be62));
        hillL.raycastTarget = false;
        Place(hillL.rectTransform, -300f, -540f, 1180f, 720f);
        var hillR = MakeImage(titlePanel.transform, circle, Hex(0x63ad56));
        hillR.raycastTarget = false;
        Place(hillR.rectTransform, 320f, -560f, 1200f, 720f);

        var meadow = MakeImage(titlePanel.transform, square, Hex(0x529b46));
        meadow.raycastTarget = false;
        Place(meadow.rectTransform, 0f, -660f, 1400f, 520f);

        var path = MakeImage(titlePanel.transform, pathSprite, Hex(0xe5c387));
        path.raycastTarget = false;
        Place(path.rectTransform, 0f, -455f, 210f, 340f);

        // Centered outlined candi.
        BuildTitleCandi(titlePanel.transform, 0f, -60f);

        // Hero on left + live Tuyul.prefab RenderTexture on right.
        var heroShadow = MakeImage(titlePanel.transform, circle, new Color(0.08f, 0.14f, 0.05f, 0.35f));
        heroShadow.raycastTarget = false;
        Place(heroShadow.rectTransform, -255f, -530f, 210f, 40f);
        var titleHeroRoot = new GameObject("TitleHeroRoot", typeof(RectTransform)).GetComponent<RectTransform>();
        titleHeroRoot.SetParent(titlePanel.transform, false);
        Place(titleHeroRoot, -255f, -385f, 260f, 300f);
        titleHeroBody = BuildHeroRigParts(titleHeroRoot, 1.08f);

        var tuyulShadow = MakeImage(titlePanel.transform, circle, new Color(0.08f, 0.14f, 0.05f, 0.35f));
        tuyulShadow.raycastTarget = false;
        Place(tuyulShadow.rectTransform, 275f, -530f, 190f, 38f);
        if (enemyRig != null)
        {
            var tuyulGo = new GameObject("TitleTuyul", typeof(RectTransform), typeof(RawImage));
            tuyulGo.transform.SetParent(titlePanel.transform, false);
            var raw = tuyulGo.GetComponent<RawImage>();
            raw.texture = enemyRt;
            raw.raycastTarget = false;
            Place(tuyulGo.GetComponent<RectTransform>(), 275f, -390f, 320f, 320f);
        }

        // Bottom dark navy tray for CTA and record.
        var bottomTray = MakeImage(titlePanel.transform, bgGradSprite, Color.white);
        bottomTray.raycastTarget = false;
        Place(bottomTray.rectTransform, 0f, -795f, 1400f, 420f);

        // Yellow-gold rounded title banner + dark subtitle pill matching Page 3.
        var banner = FramedToon(titlePanel.transform, BannerYellow, OutlineDark, OutlineDark, 44f, 0f, 540f, 840f, 178f, 12f, 16f, true);
        var titleTxt = MakeText(banner.transform, "Game Word Block", 74, OutlineDark, true);
        Stretch(titleTxt.rectTransform, 14f);

        var subPill = Panel(titlePanel.transform, OutlineDark, 24f);
        subPill.raycastTarget = false;
        Place(subPill.rectTransform, 0f, 415f, 560f, 68f);
        var subTxt = MakeText(subPill.transform, "Penjaga Kata Nusantara", 32, Color.white, true);
        Stretch(subTxt.rectTransform);

        MakeToonButton(titlePanel.transform, "MAIN", 0f, -665f, 840f, 138f, AttackBtn, AttackShadow, 58, StartStage);

        var recPill = Panel(titlePanel.transform, PanelBg, 22f);
        recPill.raycastTarget = false;
        Place(recPill.rectTransform, 0f, -815f, 840f, 72f);
        titleRecordText = MakeText(recPill.transform, "", 28, FormulaBlue, false);
        Stretch(titleRecordText.rectTransform, 16f);
    }

    void BuildTitleCandi(Transform parent, float cx, float cy)
    {
        var candi = new GameObject("TitleCandi", typeof(RectTransform)).GetComponent<RectTransform>();
        candi.SetParent(parent, false);
        Place(candi, cx, cy, 460f, 320f);

        float[] widths = { 420f, 300f, 200f };
        float[] heights = { 84f, 76f, 66f };
        float y = -80f;
        for (int i = 0; i < widths.Length; i++)
        {
            var tier = FramedToon(candi, Hex(0xdeb98a), OutlineDark, Color.clear, 18f, 0f, y, widths[i], heights[i], 8f, 0f, true);
            tier.raycastTarget = false;
            y += heights[i] - 10f;
        }
        var dome = FramedToon(candi, Hex(0xdeb98a), OutlineDark, Color.clear, 40f, 0f, y - 6f, 108f, 84f, 8f, 0f, true);
        dome.raycastTarget = false;

        var door = FramedToon(candi, Hex(0x5a3a2a), OutlineDark, Color.clear, 30f, 0f, -94f, 72f, 84f, 6f, 0f, false);
        door.raycastTarget = false;
    }

    void BuildBattlePanel()
    {
        battlePanel = new GameObject("BattlePanel", typeof(RectTransform));
        battlePanel.transform.SetParent(safeRoot, false);
        Stretch(battlePanel.GetComponent<RectTransform>());

        var vlg = battlePanel.AddComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.spacing = 12f;
        vlg.padding = new RectOffset(0, 0, 0, 18);

        BuildTopBar(battlePanel.transform);
        BuildArena(battlePanel.transform);
        BuildMiddleSection(battlePanel.transform);
        BuildGridSection(battlePanel.transform);
        BuildBottomButtons(battlePanel.transform);
    }

    void BuildTopBar(Transform parent)
    {
        var bar = MakeImage(parent, square, TopBarBg);
        var le = bar.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 114f;
        le.minHeight = 104f;

        var hlg = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(24, 24, 14, 14);
        hlg.spacing = 18f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandHeight = true;

        var leftCol = new GameObject("PlayerHpCol", typeof(RectTransform));
        leftCol.transform.SetParent(bar.transform, false);
        leftCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var leftV = leftCol.AddComponent<VerticalLayoutGroup>();
        leftV.spacing = 6f;
        leftV.childControlWidth = true;
        leftV.childControlHeight = true;

        playerHpLabel = MakeText(leftCol.transform, "KAMU 100/100", 30, HeroHpText, true);
        playerHpLabel.alignment = TextAnchor.MiddleLeft;
        playerHpLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 38f;
        playerBarFill = MakeHpBar(leftCol.transform, HeroHpFill);

        stageLabel = MakeText(bar.transform, "BAB 1 JAWA\n1 / 3", 28, Gold, true);
        var centerLe = stageLabel.gameObject.AddComponent<LayoutElement>();
        centerLe.preferredWidth = 220f;
        centerLe.flexibleWidth = 0f;

        var rightCol = new GameObject("EnemyHpCol", typeof(RectTransform));
        rightCol.transform.SetParent(bar.transform, false);
        rightCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var rightV = rightCol.AddComponent<VerticalLayoutGroup>();
        rightV.spacing = 6f;
        rightV.childControlWidth = true;
        rightV.childControlHeight = true;

        enemyHpLabel = MakeText(rightCol.transform, "TUYUL 40/40", 30, EnemyHpText, true);
        enemyHpLabel.alignment = TextAnchor.MiddleRight;
        enemyHpLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 38f;
        enemyBarFill = MakeHpBar(rightCol.transform, EnemyHpFill);
    }

    Image MakeHpBar(Transform parent, Color fillColor)
    {
        var track = Panel(parent, BarTrack, 14f);
        track.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

        var fill = PanelGrad(track.transform, fillColor, 12f);
        var rt = fill.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(3f, 3f);
        rt.offsetMax = new Vector2(-3f, -3f);
        return fill;
    }

    void BuildArena(Transform parent)
    {
        var arenaGo = new GameObject("Arena", typeof(RectTransform), typeof(RectMask2D));
        arenaGo.transform.SetParent(parent, false);
        arenaRect = arenaGo.GetComponent<RectTransform>();
        var le = arenaGo.AddComponent<LayoutElement>();
        le.preferredHeight = 470f;
        le.minHeight = 390f;
        le.flexibleHeight = 1f;

        var sky = MakeImage(arenaRect, skyGradSprite, Color.white);
        sky.raycastTarget = false;
        Stretch(sky.rectTransform);

        var sunHalo = MakeImage(arenaRect, circle, new Color(1f, 0.96f, 0.81f, 0.42f));
        sunHalo.raycastTarget = false;
        Place(sunHalo.rectTransform, 270f, 130f, 195f, 195f);
        var sun = MakeImage(arenaRect, circle, Hex(0xfff6cf));
        sun.raycastTarget = false;
        Place(sun.rectTransform, 270f, 130f, 108f, 108f);

        MakeCloud(arenaRect, -330f, 145f, 1.0f);
        MakeCloud(arenaRect, 395f, 168f, 0.72f);

        // Volcano smoke puffs above the mountain peak.
        MakePuff(arenaRect, 18f, 94f, 34f);
        MakePuff(arenaRect, 48f, 126f, 44f);
        MakePuff(arenaRect, 90f, 160f, 54f);

        var mtn = MakeImage(arenaRect, mtnSprite, Color.white);
        mtn.raycastTarget = false;
        Place(mtn.rectTransform, 12f, -32f, 560f, 250f);

        var hillL = MakeImage(arenaRect, circle, Hex(0x7cc06a));
        hillL.raycastTarget = false;
        Place(hillL.rectTransform, -260f, -210f, 820f, 340f);
        var hillR = MakeImage(arenaRect, circle, Hex(0x69b25c));
        hillR.raycastTarget = false;
        Place(hillR.rectTransform, 260f, -215f, 860f, 340f);

        // Background small trees + foreground stylized trees matching Page 1.
        BuildTree(arenaRect, -310f, -40f, 0.56f);
        BuildTree(arenaRect, 305f, -45f, 0.52f);
        BuildBattleCandi(arenaRect);
        BuildTree(arenaRect, -455f, 5f, 1.0f);
        BuildTree(arenaRect, 455f, 15f, 1.08f);

        var ground = MakeImage(arenaRect, square, Hex(0x5fa84d));
        ground.raycastTarget = false;
        Place(ground.rectTransform, 0f, -198f, 1200f, 158f);

        var path = MakeImage(arenaRect, pathSprite, Hex(0xebd09a));
        path.raycastTarget = false;
        Place(path.rectTransform, 0f, -198f, 250f, 155f);

        // Two small decorative path stones.
        MakeStone(arenaRect, -175f, -192f, 46f, 26f);
        MakeStone(arenaRect, 195f, -198f, 40f, 22f);

        var heroShadow = MakeImage(arenaRect, circle, new Color(0.1f, 0.16f, 0.06f, 0.35f));
        heroShadow.raycastTarget = false;
        Place(heroShadow.rectTransform, -285f, -184f, 200f, 38f);
        var enemyShadow = MakeImage(arenaRect, circle, new Color(0.1f, 0.16f, 0.06f, 0.35f));
        enemyShadow.raycastTarget = false;
        Place(enemyShadow.rectTransform, 280f, -184f, 206f, 40f);

        // Hero on left
        var rootGo = new GameObject("HeroPlaceholder", typeof(RectTransform));
        rootGo.transform.SetParent(arenaRect, false);
        heroRoot = rootGo.GetComponent<RectTransform>();
        heroBasePos = new Vector2(-285f, -50f);
        Place(heroRoot, heroBasePos.x, heroBasePos.y, 240f, 280f);
        heroBody = BuildHeroRigParts(heroRoot, 1.0f);

        // Enemy RenderTexture on right
        var enemyGo = new GameObject("EnemySlot", typeof(RectTransform));
        enemyGo.transform.SetParent(arenaRect, false);
        enemySlot = enemyGo.GetComponent<RectTransform>();
        Place(enemySlot, 280f, -40f, 340f, 340f);

        if (enemyRig != null)
        {
            var raw = enemyGo.AddComponent<RawImage>();
            raw.texture = enemyRt;
            raw.raycastTarget = false;
        }
        else
        {
            var fb = MakeImage(enemySlot, circle, Color.white);
            enemyFallbackBody = fb.rectTransform;
            Place(enemyFallbackBody, 0f, -20f, 220f, 220f);
        }

        // Reaction bubble above hero
        var bubbleImg = Panel(arenaRect, Color.white, 26f);
        bubbleImg.raycastTarget = false;
        var bShadow = bubbleImg.gameObject.AddComponent<Shadow>();
        bShadow.effectColor = Hex(0xc8b89a);
        bShadow.effectDistance = new Vector2(0f, -7f);
        reactionBubble = bubbleImg.rectTransform;
        Place(reactionBubble, -260f, 130f, 270f, 70f);
        reactionText = MakeText(reactionBubble, "Mantap!", 36, Ink, true);
        Stretch(reactionText.rectTransform);
        reactionBubble.gameObject.SetActive(false);

        // Intermission banner
        var bannerImg = FramedToon(arenaRect, PanelBg, Gold, PanelShadow, 24f, 0f, 20f, 640f, 94f, 6f, 8f, false);
        bannerRect = bannerImg.transform.parent.GetComponent<RectTransform>();
        bannerText = MakeText(bannerImg.transform, "", 40, DamageYellow, true);
        Stretch(bannerText.rectTransform);
        bannerRect.gameObject.SetActive(false);
    }

    void MakePuff(Transform parent, float x, float y, float size)
    {
        var p = MakeImage(parent, circle, new Color(0.94f, 0.95f, 0.99f, 0.88f));
        p.raycastTarget = false;
        Place(p.rectTransform, x, y, size, size);
    }

    void MakeStone(Transform parent, float x, float y, float w, float h)
    {
        var s = MakeImage(parent, rounded, Hex(0xa6abbc));
        s.raycastTarget = false;
        Place(s.rectTransform, x, y, w, h);
    }

    void BuildTree(Transform parent, float x, float y, float scale)
    {
        var t = new GameObject("Tree", typeof(RectTransform)).GetComponent<RectTransform>();
        t.SetParent(parent, false);
        Place(t, x, y, 160f * scale, 260f * scale);

        var trunk = MakeImage(t, square, Hex(0x6a4a32));
        trunk.raycastTarget = false;
        Place(trunk.rectTransform, 0f, -70f * scale, 22f * scale, 165f * scale);

        var trunkDark = MakeImage(t, square, Hex(0x4f3624));
        trunkDark.raycastTarget = false;
        Place(trunkDark.rectTransform, 5.5f * scale, -70f * scale, 11f * scale, 165f * scale);

        var crown = MakeImage(t, treeCrownSprite, Color.white);
        crown.raycastTarget = false;
        Place(crown.rectTransform, 0f, 45f * scale, 165f * scale, 165f * scale);
    }

    void MakeCloud(Transform parent, float x, float y, float scale)
    {
        var g = new GameObject("Cloud", typeof(RectTransform)).GetComponent<RectTransform>();
        g.SetParent(parent, false);
        Place(g, x, y, 160f * scale, 60f * scale);
        var c1 = MakeImage(g, circle, new Color(1f, 1f, 1f, 0.92f));
        c1.raycastTarget = false;
        Place(c1.rectTransform, -20f * scale, 0f, 120f * scale, 46f * scale);
        var c2 = MakeImage(g, circle, new Color(1f, 1f, 1f, 0.92f));
        c2.raycastTarget = false;
        Place(c2.rectTransform, 25f * scale, 12f * scale, 84f * scale, 52f * scale);
    }

    void BuildBattleCandi(Transform parent)
    {
        var candi = new GameObject("Candi", typeof(RectTransform)).GetComponent<RectTransform>();
        candi.SetParent(parent, false);
        Place(candi, 0f, -60f, 270f, 200f);

        float[] widths = { 230f, 182f, 138f, 98f, 62f };
        for (int i = 0; i < widths.Length; i++)
        {
            float y = -62f + i * 26f;
            var front = MakeImage(candi, square, Hex(0xd6ad80));
            front.raycastTarget = false;
            Place(front.rectTransform, -4f, y, widths[i], 28f);

            var topEdge = MakeImage(candi, square, Hex(0xecd0a6));
            topEdge.raycastTarget = false;
            Place(topEdge.rectTransform, -4f, y + 12f, widths[i], 5f);

            var side = MakeImage(candi, square, Hex(0x9a7154));
            side.raycastTarget = false;
            Place(side.rectTransform, widths[i] * 0.5f + 2f, y + 2f, 14f, 28f);
        }
        var spire = MakeImage(candi, circle, Hex(0xd6ad80));
        spire.raycastTarget = false;
        Place(spire.rectTransform, -4f, 64f, 44f, 52f);

        var door = MakeImage(candi, rounded, Hex(0x5a3a2a));
        door.raycastTarget = false;
        Place(door.rectTransform, -4f, -52f, 30f, 46f);
    }

    RectTransform BuildHeroRigParts(Transform parent, float scale)
    {
        var bodyGo = new GameObject("HeroBody", typeof(RectTransform));
        bodyGo.transform.SetParent(parent, false);
        var body = bodyGo.GetComponent<RectTransform>();
        body.pivot = new Vector2(0.5f, 0f);
        Place(body, 0f, -120f * scale, 240f * scale, 260f * scale);

        // Feet + legs
        MakeHeroPart(body, circle, Hex(0x4a3030), -22f * scale, 10f * scale, 40f * scale, 20f * scale);
        MakeHeroPart(body, circle, Hex(0x4a3030), 22f * scale, 10f * scale, 40f * scale, 20f * scale);
        MakeHeroPart(body, rounded, Hex(0xdfa170), -22f * scale, 34f * scale, 26f * scale, 46f * scale);
        MakeHeroPart(body, rounded, Hex(0xdfa170), 22f * scale, 34f * scale, 26f * scale, 46f * scale);
        // Sarung hijau + golden batik dots
        MakeHeroPart(body, roundedGrad, Hex(0x36ad76), 0f, 72f * scale, 112f * scale, 64f * scale);
        MakeDot(body, Gold, -28f * scale, 70f * scale, 9f * scale);
        MakeDot(body, Gold, 0f, 62f * scale, 9f * scale);
        MakeDot(body, Gold, 28f * scale, 72f * scale, 9f * scale);
        // Baju putih + sabuk
        MakeHeroPart(body, roundedGrad, Hex(0xf8f5ef), 0f, 120f * scale, 112f * scale, 66f * scale);
        MakeHeroPart(body, square, Hex(0x9a6232), 0f, 92f * scale, 108f * scale, 16f * scale);
        MakeHeroPart(body, circle, Gold, 0f, 92f * scale, 20f * scale, 20f * scale);
        // Keris + glow
        var kGlow = MakeImage(body, circle, new Color(1f, 0.9f, 0.54f, 0.45f));
        kGlow.raycastTarget = false;
        PlaceBottom(kGlow.rectTransform, 88f * scale, 158f * scale, 52f * scale, 52f * scale);
        var keris = MakeHeroPart(body, rounded, Hex(0xe8eef8), 86f * scale, 152f * scale, 16f * scale, 82f * scale);
        keris.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -18f);
        MakeHeroPart(body, circle, Gold, 72f * scale, 118f * scale, 22f * scale, 22f * scale);
        // Udeng tail behind head
        var tail = MakeHeroPart(body, rounded, Hex(0xd4353d), -62f * scale, 214f * scale, 34f * scale, 24f * scale);
        tail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 24f);
        // Head + highlight
        MakeHeroPart(body, circle, Hex(0xf0bd8c), 0f, 198f * scale, 124f * scale, 124f * scale);
        // Udeng merah + gold band
        MakeHeroPart(body, roundedGrad, Hex(0xdf3b44), 0f, 240f * scale, 124f * scale, 52f * scale);
        MakeHeroPart(body, square, Gold, 0f, 220f * scale, 112f * scale, 10f * scale);
        // Eyes with white shine, cheeks, smile
        MakeDot(body, OutlineDark, 15f * scale, 194f * scale, 17f * scale, 23f * scale);
        MakeDot(body, OutlineDark, 42f * scale, 196f * scale, 17f * scale, 23f * scale);
        MakeDot(body, Color.white, 18f * scale, 199f * scale, 6f * scale);
        MakeDot(body, Color.white, 45f * scale, 201f * scale, 6f * scale);
        MakeDot(body, new Color(1f, 0.54f, 0.48f, 0.62f), 4f * scale, 173f * scale, 22f * scale, 13f * scale);
        MakeDot(body, new Color(1f, 0.54f, 0.48f, 0.62f), 50f * scale, 176f * scale, 18f * scale, 12f * scale);
        MakeDot(body, Hex(0x7a2a2a), 29f * scale, 169f * scale, 22f * scale, 11f * scale);

        return body;
    }

    Image MakeHeroPart(Transform parent, Sprite sp, Color fill, float x, float y, float w, float h)
    {
        var img = MakeImage(parent, sp, fill);
        img.raycastTarget = false;
        if (sp == rounded || sp == roundedGrad) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 2.2f; }
        PlaceBottom(img.rectTransform, x, y, w, h);
        var ol = img.gameObject.AddComponent<Outline>();
        ol.effectColor = OutlineDark;
        ol.effectDistance = new Vector2(4f, -4f);
        return img;
    }

    void MakeDot(Transform parent, Color c, float x, float y, float w, float h = -1f)
    {
        var img = MakeImage(parent, circle, c);
        img.raycastTarget = false;
        PlaceBottom(img.rectTransform, x, y, w, h < 0f ? w : h);
    }

    static void PlaceBottom(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    void BuildMiddleSection(Transform parent)
    {
        var mid = new GameObject("MiddleSection", typeof(RectTransform));
        mid.transform.SetParent(parent, false);
        var vlg = mid.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(32, 32, 4, 4);
        vlg.spacing = 12f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var intentWrap = PanelGrad(mid.transform, PanelBg, 22f);
        intentPanelBg = intentWrap;
        intentWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 76f;
        var sh = intentWrap.gameObject.AddComponent<Shadow>();
        sh.effectColor = PanelShadow;
        sh.effectDistance = new Vector2(0f, -8f);

        var intentH = intentWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
        intentH.padding = new RectOffset(26, 26, 10, 10);
        intentH.spacing = 16f;
        intentH.childControlWidth = true;
        intentH.childControlHeight = true;
        intentH.childForceExpandWidth = false;

        intentNameText = MakeText(intentWrap.transform, "TUYUL", 34, EnemyHpText, true);
        intentNameText.alignment = TextAnchor.MiddleLeft;
        intentNameText.gameObject.AddComponent<LayoutElement>().preferredWidth = 220f;

        intentAtkText = MakeText(intentWrap.transform, "Cakar 5", 32, Color.white, false);
        intentAtkText.alignment = TextAnchor.MiddleLeft;
        intentAtkText.gameObject.AddComponent<LayoutElement>().preferredWidth = 190f;

        intentTelegraphText = MakeText(intentWrap.transform, "Curi huruf dalam 2", 32, Gold, true);
        intentTelegraphText.alignment = TextAnchor.MiddleRight;
        intentTelegraphText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var wordRow = new GameObject("WordRow", typeof(RectTransform));
        wordRow.transform.SetParent(mid.transform, false);
        wordRowRect = wordRow.GetComponent<RectTransform>();
        wordRow.AddComponent<LayoutElement>().preferredHeight = 82f;

        var wordH = wordRow.AddComponent<HorizontalLayoutGroup>();
        wordH.spacing = 16f;
        wordH.childAlignment = TextAnchor.MiddleCenter;
        wordH.childControlWidth = true;
        wordH.childControlHeight = true;
        wordH.childForceExpandWidth = false;

        wordDisplayText = MakeText(wordRow.transform, "", 58, Color.white, true);
        wordDisplayText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        formulaText = MakeText(wordRow.transform, "", 32, FormulaBlue, false);
        formulaText.gameObject.AddComponent<LayoutElement>().preferredWidth = 180f;

        damagePreviewText = MakeText(wordRow.transform, "", 56, DamageYellow, true);
        damagePreviewText.gameObject.AddComponent<LayoutElement>().preferredWidth = 96f;

        undoButton = MakeInlineButton(wordRow.transform, "Hapus", 126f, 64f, Hex(0x355c82), PanelShadow, 26, OnUndo);

        logText = MakeText(mid.transform, "", 26, new Color(0.82f, 0.91f, 1f, 0.85f), false);
        logText.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

        var pusakaRow = new GameObject("PusakaRow", typeof(RectTransform));
        pusakaRow.transform.SetParent(mid.transform, false);
        pusakaRow.AddComponent<LayoutElement>().preferredHeight = 64f;
        var pH = pusakaRow.AddComponent<HorizontalLayoutGroup>();
        pH.spacing = 18f;
        pH.childControlWidth = true;
        pH.childControlHeight = true;
        pH.childForceExpandWidth = true;
        for (int i = 0; i < 3; i++)
        {
            var slot = Panel(pusakaRow.transform, Hex(0x1a3856), 20f);
            slot.raycastTarget = false;
            var ol = slot.gameObject.AddComponent<Outline>();
            ol.effectColor = Hex(0x3c6a94);
            ol.effectDistance = new Vector2(2f, -2f);
            var lbl = MakeText(slot.transform, $"Pusaka {i + 1} (Segera)", 24, Hex(0x8fb2d4), false);
            Stretch(lbl.rectTransform);
        }
    }

    void BuildGridSection(Transform parent)
    {
        var holder = new GameObject("GridHolder", typeof(RectTransform));
        holder.transform.SetParent(parent, false);
        var le = holder.AddComponent<LayoutElement>();
        le.preferredHeight = 755f;
        le.minHeight = 680f;

        var boardRt = new GameObject("Board4x4", typeof(RectTransform)).GetComponent<RectTransform>();
        boardRt.SetParent(holder.transform, false);
        Place(boardRt, 0f, 0f, 796f, 756f);

        const float tileW = 180f, tileH = 170f, gap = 24f;
        for (int i = 0; i < Battle.Size; i++)
        {
            int idx = i;
            int col = i % 4;
            int row = i / 4;
            float x = (col - 1.5f) * (tileW + gap);
            float y = (1.5f - row) * (tileH + gap);
            tileHomePos[i] = new Vector2(x, y);

            var tileRoot = new GameObject("Tile_" + i, typeof(RectTransform), typeof(CanvasGroup));
            tileRoot.transform.SetParent(boardRt, false);
            var rt = tileRoot.GetComponent<RectTransform>();
            Place(rt, x, y, tileW, tileH);
            tileGroups[i] = tileRoot.GetComponent<CanvasGroup>();

            var depth = Panel(tileRoot.transform, TileShadow, 26f);
            depth.raycastTarget = false;
            var dRt = depth.rectTransform;
            dRt.anchorMin = Vector2.zero;
            dRt.anchorMax = Vector2.one;
            dRt.offsetMin = new Vector2(0f, -11f);
            dRt.offsetMax = new Vector2(0f, -11f);
            tileDepths[i] = depth;

            var face = PanelGrad(tileRoot.transform, TileCream, 26f);
            Stretch(face.rectTransform);
            tileFaces[i] = face;

            var btn = tileRoot.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = face;
            btn.onClick.AddListener(() => OnTile(idx));
            tiles[i] = btn;

            var letterTxt = MakeText(face.rectTransform, "", 92, Ink, true);
            Stretch(letterTxt.rectTransform);
            tileLetters[i] = letterTxt;

            var valTxt = MakeText(face.rectTransform, "", 30, ValueInk, true);
            valTxt.alignment = TextAnchor.LowerRight;
            Stretch(valTxt.rectTransform, 14f);
            tileValues[i] = valTxt;

            var badgeTxt = MakeText(face.rectTransform, "", 24, Ink, true);
            badgeTxt.alignment = TextAnchor.UpperLeft;
            Stretch(badgeTxt.rectTransform, 12f);
            tileBadges[i] = badgeTxt;
        }
    }

    void BuildBottomButtons(Transform parent)
    {
        var row = new GameObject("ActionButtons", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        row.AddComponent<LayoutElement>().preferredHeight = 128f;

        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(32, 32, 6, 8);
        hlg.spacing = 22f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        shuffleButton = MakeInlineButton(row.transform, "Acak", 220f, 114f, ShuffleBtn, ShuffleShadow, 42, OnShuffle);

        attackButton = MakeInlineButton(row.transform, "SERANG!", 0f, 114f, AttackBtn, AttackShadow, 54, OnAttack);
        attackButton.GetComponent<LayoutElement>().flexibleWidth = 1f;
        attackGroup = attackButton.gameObject.AddComponent<CanvasGroup>();

        var menuBtn = MakeInlineButton(row.transform, "", 124f, 114f, PanelBg, PanelShadow, 36, () => TogglePause(true));
        for (int i = -1; i <= 1; i++)
        {
            var line = Panel(menuBtn.transform, Color.white, 4f);
            line.raycastTarget = false;
            Place(line.rectTransform, 0f, i * 20f, 52f, 9f);
        }
    }

    void BuildResultPanel()
    {
        resultBackdrop = MakeImage(safeRoot, bgGradSprite, Color.white);
        resultPanel = resultBackdrop.gameObject;
        resultPanel.name = "ResultPanel";
        Stretch(resultBackdrop.rectTransform);

        // Win decorative elements: gold banner + 3 toon stars (Page 5 feel).
        winVisuals = new GameObject("WinVisuals", typeof(RectTransform));
        winVisuals.transform.SetParent(resultPanel.transform, false);
        Stretch(winVisuals.GetComponent<RectTransform>());

        var sunburst = MakeImage(winVisuals.transform, sunburstSprite, new Color(0.55f, 0.80f, 1f, 0.14f));
        sunburst.raycastTarget = false;
        Place(sunburst.rectTransform, 0f, 440f, 1480f, 1480f);

        var winBanner = FramedToon(winVisuals.transform, BannerYellow, OutlineDark, OutlineDark, 40f, 0f, 650f, 660f, 152f, 12f, 14f, true);
        winBanner.raycastTarget = false;

        BuildStar(winVisuals.transform, -170f, 455f, 115f, -10f);
        BuildStar(winVisuals.transform, 0f, 485f, 146f, 0f);
        BuildStar(winVisuals.transform, 170f, 455f, 115f, 10f);

        // Lose decorative elements: night crescent moon + stars (Page 6 feel).
        loseVisuals = new GameObject("LoseVisuals", typeof(RectTransform));
        loseVisuals.transform.SetParent(resultPanel.transform, false);
        Stretch(loseVisuals.GetComponent<RectTransform>());

        var moon = MakeImage(loseVisuals.transform, moonSprite, Hex(0xf2ebc4));
        moon.raycastTarget = false;
        Place(moon.rectTransform, 270f, 665f, 175f, 175f);

        Vector2[] starDots = { new Vector2(-360, 740), new Vector2(-190, 810), new Vector2(110, 790), new Vector2(400, 560), new Vector2(-390, 510) };
        foreach (var p in starDots)
        {
            var dot = MakeImage(loseVisuals.transform, circle, new Color(1f, 1f, 1f, 0.78f));
            dot.raycastTarget = false;
            Place(dot.rectTransform, p.x, p.y, 12f, 12f);
        }

        // Shared title + subtitle.
        resultTitleText = MakeText(resultPanel.transform, "MENANG!", 88, OutlineDark, true);
        Place(resultTitleText.rectTransform, 0f, 650f, 780f, 140f);

        resultSubText = MakeText(resultPanel.transform, "", 34, Color.white, false);
        Place(resultSubText.rectTransform, 0f, 345f, 880f, 90f);

        // Contextual tip card shown on Lose screen (Page 6).
        var tipCard = PanelGrad(resultPanel.transform, Hex(0x232a4c), 24f);
        tipCard.raycastTarget = false;
        loseTipsBox = tipCard.gameObject;
        Place(tipCard.rectTransform, 0f, 185f, 880f, 165f);
        var tipHeader = MakeText(tipCard.transform, "TIPS", 28, Gold, true);
        tipHeader.alignment = TextAnchor.UpperLeft;
        Stretch(tipHeader.rectTransform, 24f);
        loseTipText = MakeText(tipCard.transform, "", 28, Color.white, false);
        loseTipText.alignment = TextAnchor.LowerLeft;
        var tipRt = loseTipText.rectTransform;
        tipRt.anchorMin = Vector2.zero;
        tipRt.anchorMax = Vector2.one;
        tipRt.offsetMin = new Vector2(24f, 18f);
        tipRt.offsetMax = new Vector2(-24f, -54f);

        // Stats card (two-column alignment matching Page 5).
        var statsCard = FramedToon(resultPanel.transform, PanelBg, PanelShadow, PanelShadow, 28f, 0f, -105f, 880f, 355f, 6f, 10f, true);
        resultStatsLeft = MakeText(statsCard.transform, "", 34, FormulaBlue, false);
        resultStatsLeft.alignment = TextAnchor.MiddleLeft;
        resultStatsLeft.lineSpacing = 1.24f;
        var lRt = resultStatsLeft.rectTransform;
        lRt.anchorMin = new Vector2(0f, 0f); lRt.anchorMax = new Vector2(0.6f, 1f);
        lRt.offsetMin = new Vector2(36f, 20f); lRt.offsetMax = new Vector2(0f, -20f);

        resultStatsRight = MakeText(statsCard.transform, "", 36, DamageYellow, true);
        resultStatsRight.alignment = TextAnchor.MiddleRight;
        resultStatsRight.lineSpacing = 1.24f;
        var rRt = resultStatsRight.rectTransform;
        rRt.anchorMin = new Vector2(0.55f, 0f); rRt.anchorMax = new Vector2(1f, 1f);
        rRt.offsetMin = new Vector2(0f, 20f); rRt.offsetMax = new Vector2(-36f, -20f);

        resultRecordText = MakeText(resultPanel.transform, "", 30, Gold, true);
        Place(resultRecordText.rectTransform, 0f, -345f, 880f, 64f);

        var retryBtn = MakeToonButton(resultPanel.transform, "Main lagi", 0f, -490f, 760f, 128f, AttackBtn, AttackShadow, 48, StartStage);
        resultRetryLabel = retryBtn.GetComponentInChildren<Text>();

        MakeToonButton(resultPanel.transform, "Ke judul", 0f, -645f, 760f, 110f, PanelBg, PanelShadow, 42, ShowTitle);
    }

    void BuildStar(Transform parent, float x, float y, float size, float rot)
    {
        var bg = MakeImage(parent, starSprite, OutlineDark);
        bg.raycastTarget = false;
        Place(bg.rectTransform, x, y, size + 14f, size + 14f);
        bg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);

        var fg = MakeImage(parent, starSprite, DamageYellow);
        fg.raycastTarget = false;
        Place(fg.rectTransform, x, y, size, size);
        fg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    void BuildPausePanel()
    {
        pausePanel = MakeImage(safeRoot, square, new Color(0.04f, 0.08f, 0.14f, 0.78f)).gameObject;
        pausePanel.name = "PausePanel";
        Stretch(pausePanel.GetComponent<RectTransform>());

        var card = FramedToon(pausePanel.transform, PanelBg, OutlineDark, PanelShadow, 32f, 0f, 0f, 760f, 660f, 10f, 12f, true);

        var title = MakeText(card.transform, "Jeda", 68, DamageYellow, true);
        Place(title.rectTransform, 0f, 215f, 680f, 96f);

        MakeToonButton(card.transform, "Lanjut", 0f, 75f, 520f, 114f, AttackBtn, AttackShadow, 46, () => TogglePause(false));
        MakeToonButton(card.transform, "Ulang Stage", 0f, -65f, 520f, 114f, ShuffleBtn, ShuffleShadow, 44, StartStage);
        MakeToonButton(card.transform, "Ke Judul", 0f, -205f, 520f, 114f, DangerBtn, DangerShadow, 44, ShowTitle);
    }

    Button MakeInlineButton(Transform parent, string label, float width, float height, Color fill, Color depthCol, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("Btn_" + (string.IsNullOrEmpty(label) ? "Icon" : label), typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var le = go.AddComponent<LayoutElement>();
        if (width > 0f) le.preferredWidth = width;
        le.preferredHeight = height;

        var depth = Panel(go.transform, depthCol, 24f);
        depth.raycastTarget = false;
        var dRt = depth.rectTransform;
        dRt.anchorMin = Vector2.zero;
        dRt.anchorMax = Vector2.one;
        dRt.offsetMin = new Vector2(0f, -10f);
        dRt.offsetMax = new Vector2(0f, -10f);

        var face = PanelGrad(go.transform, fill, 24f);
        Stretch(face.rectTransform);

        var b = go.AddComponent<Button>();
        b.targetGraphic = face;
        b.onClick.AddListener(() => { StartCoroutine(Pop(go.transform, 1.06f)); onClick(); });

        if (!string.IsNullOrEmpty(label))
        {
            var txt = MakeText(face.rectTransform, label, fontSize, Color.white, true);
            var sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = depthCol;
            sh.effectDistance = new Vector2(0f, -4f);
            Stretch(txt.rectTransform);
        }
        return b;
    }

    Button MakeToonButton(Transform parent, string label, float x, float y, float w, float h, Color fill, Color depthCol, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("Btn_" + label, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Place(go.GetComponent<RectTransform>(), x, y, w, h);

        var depth = Panel(go.transform, depthCol, 28f);
        depth.raycastTarget = false;
        var dRt = depth.rectTransform;
        dRt.anchorMin = Vector2.zero;
        dRt.anchorMax = Vector2.one;
        dRt.offsetMin = new Vector2(0f, -12f);
        dRt.offsetMax = new Vector2(0f, -12f);

        var face = PanelGrad(go.transform, fill, 28f);
        Stretch(face.rectTransform);

        var b = go.AddComponent<Button>();
        b.targetGraphic = face;
        b.onClick.AddListener(() => { StartCoroutine(Pop(go.transform, 1.05f)); onClick(); });

        var txt = MakeText(face.rectTransform, label, fontSize, Color.white, true);
        var sh = txt.gameObject.AddComponent<Shadow>();
        sh.effectColor = depthCol;
        sh.effectDistance = new Vector2(0f, -4f);
        Stretch(txt.rectTransform);
        return b;
    }

    Image FramedToon(Transform parent, Color fill, Color outlineCol, Color shadowCol, float radius, float x, float y, float w, float h, float thick, float drop, bool gradientFill)
    {
        var frame = Panel(parent, outlineCol, radius);
        Place(frame.rectTransform, x, y, w, h);
        if (drop > 0f && shadowCol.a > 0f)
        {
            var sh = frame.gameObject.AddComponent<Shadow>();
            sh.effectColor = shadowCol;
            sh.effectDistance = new Vector2(0f, -drop);
        }

        var inner = gradientFill
            ? PanelGrad(frame.rectTransform, fill, Mathf.Max(4f, radius - thick))
            : Panel(frame.rectTransform, fill, Mathf.Max(4f, radius - thick));
        Stretch(inner.rectTransform, thick);
        return inner;
    }

    Image Panel(Transform parent, Color c, float radius)
    {
        var img = MakeImage(parent, rounded, c);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 32f / Mathf.Max(2f, radius);
        return img;
    }

    Image PanelGrad(Transform parent, Color c, float radius)
    {
        var img = MakeImage(parent, roundedGrad, c);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 32f / Mathf.Max(2f, radius);
        return img;
    }

    Image MakeImage(Transform parent, Sprite sprite, Color c)
    {
        var go = new GameObject("Image", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = c;
        return img;
    }

    Text MakeText(Transform parent, string s, int size, Color c, bool bold)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = bold ? fontBold : fontRegular;
        t.fontSize = size;
        t.color = c;
        t.fontStyle = FontStyle.Normal;
        t.text = s;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void Stretch(RectTransform rt, float pad = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.one * pad;
        rt.offsetMax = -Vector2.one * pad;
    }

    static Color Hex(int rgb) =>
        new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);

    static Sprite MakeRounded(int n, int r, bool verticalShade)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
        {
            float v = y / (float)(n - 1);
            float shade = verticalShade ? Mathf.Lerp(0.84f, 1.0f, v) : 1f;
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(Mathf.Clamp(x + 0.5f, r, n - r), Mathf.Clamp(y + 0.5f, r, n - r));
                float a = Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), p) + 0.5f);
                tex.SetPixel(x, y, new Color(shade, shade, shade, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    static Sprite MakeRadialRounded(int n, int r, Color inner, Color outer)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        var center = new Vector2(n * 0.4f, n * 0.68f);
        float maxDist = n * 0.72f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(Mathf.Clamp(x + 0.5f, r, n - r), Mathf.Clamp(y + 0.5f, r, n - r));
                float a = Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), p) + 0.5f);
                float t = Mathf.Clamp01(Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center) / maxDist);
                Color col = Color.Lerp(inner, outer, t);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeGradient(Color top, Color bottom)
    {
        var tex = new Texture2D(1, 2) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        tex.SetPixel(0, 0, bottom);
        tex.SetPixel(0, 1, top);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 2), Vector2.one * 0.5f);
    }

    static Sprite MakeThreeStopGradient(Color top, Color mid, Color bottom)
    {
        var tex = new Texture2D(1, 3) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        tex.SetPixel(0, 0, bottom);
        tex.SetPixel(0, 1, mid);
        tex.SetPixel(0, 2, top);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 3), Vector2.one * 0.5f);
    }

    static Sprite MakeCircle(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        float r = n / 2f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)))));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Two-tone volcano silhouette matching the mockup mountain.
    static Sprite MakeMountainSprite(int w, int h)
    {
        var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
        Color leftTop = Hex(0x6f78bf), leftBot = Hex(0xa9b8e8);
        Color rightTop = Hex(0x5a62a8), rightBot = Hex(0x8896cf);
        for (int y = 0; y < h; y++)
        {
            float vy = y / (float)(h - 1);
            float half = Mathf.Lerp(w * 0.48f, w * 0.045f, vy);
            float cx = w * 0.5f;
            float ridge = cx + Mathf.Lerp(w * 0.14f, 0f, vy);
            for (int x = 0; x < w; x++)
            {
                float d = half - Mathf.Abs(x - cx);
                float a = Mathf.Clamp01(d);
                Color col = x > ridge ? Color.Lerp(rightBot, rightTop, vy) : Color.Lerp(leftBot, leftTop, vy);
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }

    // Seven-sided faceted green canopy matching the stylized toon trees in Page 1.
    static Sprite MakeTreeCrownSprite(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        float r = n * 0.46f;
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        Color[] wedges = { Hex(0x8fd45e), Hex(0x6fbf4e), Hex(0x4f9e3e), Hex(0x3c8034), Hex(0x4f9e3e), Hex(0x6fbf4e), Hex(0x8fd45e) };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - c;
                float ang = Mathf.Atan2(d.y, d.x);
                float sector = (Mathf.PI * 2f) / 7f;
                float local = Mathf.Abs(((ang + Mathf.PI * 2f + Mathf.PI * 0.5f) % sector) - sector * 0.5f);
                float polyR = r * Mathf.Cos(sector * 0.5f) / Mathf.Cos(local);
                float a = Mathf.Clamp01(polyR - d.magnitude + 0.5f);
                int idx = Mathf.FloorToInt(((ang + Mathf.PI * 2.5f) % (Mathf.PI * 2f)) / sector) % 7;
                Color col = wedges[idx];
                col.a = a;
                tex.SetPixel(x, y, col);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeStarSprite(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        float outerR = n * 0.46f, innerR = n * 0.22f;
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - c;
                float ang = Mathf.Atan2(d.y, d.x) - Mathf.PI * 0.5f;
                float sector = Mathf.PI * 2f / 5f;
                float local = Mathf.Abs(((ang + Mathf.PI * 4f) % sector) - sector * 0.5f);
                float t = local / (sector * 0.5f);
                float maxR = Mathf.Lerp(innerR, outerR, t);
                float a = Mathf.Clamp01(maxR - d.magnitude + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeMoonSprite(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        float r = n * 0.44f;
        Vector2 c1 = new Vector2(n * 0.48f, n * 0.5f);
        Vector2 c2 = new Vector2(n * 0.65f, n * 0.58f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float a1 = Mathf.Clamp01(r - Vector2.Distance(p, c1));
                float a2 = Mathf.Clamp01((r * 0.85f) - Vector2.Distance(p, c2));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(a1 - a2)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Soft radial rays for Win screen background matching Page 5.
    static Sprite MakeSunburstSprite(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        float maxR = n * 0.5f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - c;
                float r = d.magnitude / maxR;
                float ang = Mathf.Atan2(d.y, d.x);
                float ray = Mathf.Sin(ang * 12f) > 0f ? 1f : 0f;
                float fade = Mathf.Clamp01(1f - r * r);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, ray * fade));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeTrapezoidSprite(int w, int h, float topWidthFrac, float botWidthFrac)
    {
        var tex = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
        {
            float vy = y / (float)(h - 1);
            float half = Mathf.Lerp(botWidthFrac, topWidthFrac, vy) * w * 0.5f;
            float shade = Mathf.Lerp(0.88f, 1.0f, vy);
            for (int x = 0; x < w; x++)
            {
                float a = Mathf.Clamp01(half - Mathf.Abs((x + 0.5f) - w * 0.5f) + 0.5f);
                tex.SetPixel(x, y, new Color(shade, shade, shade, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }
}
