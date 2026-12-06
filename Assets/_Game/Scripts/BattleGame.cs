using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Layar judul, battle, menang, kalah, dan jeda bergaya PAPERCRAFT (TASK-004).
// Karakter memakai PaperPuppet uGUI (ganti 5 pose + bayangan kertas) langsung di dalam Canvas
// agar Layer 5 (pohon depan) berada di depan karakter dan hemat performa di Android murah.
public class BattleGame : MonoBehaviour
{
    const string PrefBestDamage = "GWB_BestDamage";
    const string PrefBestWinTurns = "GWB_BestWinTurns";

    // Palet resmi papercraft (AGENTS.md + TASK-004): kertas krem hangat, tepi coklat, bayangan #5a3a1e 35%.
    static readonly Color PaperBgCream = Hex(0xefe6d4);
    static readonly Color PaperCard = Hex(0xf4ecdc);
    static readonly Color PaperCardAlt = Hex(0xebe0ca);
    static readonly Color PaperTile = Hex(0xf8f1e2);
    static readonly Color PaperTilePicked = Hex(0xf4d67c);
    static readonly Color PaperTileFire = Hex(0xe56b38);
    static readonly Color PaperTileHeal = Hex(0x82b562);
    static readonly Color PaperTileLocked = Hex(0x9d907e);
    static readonly Color PaperBorder = Hex(0x6a4524);
    static readonly Color PaperInk = Hex(0x3a2414);
    static readonly Color PaperInkSoft = Hex(0x6c5038);
    static readonly Color PaperShadow = new Color(90f / 255f, 58f / 255f, 30f / 255f, 0.35f);
    static readonly Color PaperShadowStrong = new Color(74f / 255f, 44f / 255f, 20f / 255f, 0.42f);
    static readonly Color RibbonTailRed = Hex(0xc44c34);
    static readonly Color RibbonTailNight = Hex(0x6f4b78);
    static readonly Color HpTrackDark = Hex(0x5a432f);
    static readonly Color HeroHpFill = Hex(0x7fb05a);
    static readonly Color HeroHpText = Hex(0x3b6b28);
    static readonly Color EnemyHpFill = Hex(0xc4473a);
    static readonly Color EnemyHpText = Hex(0x9e3127);
    static readonly Color TelegraphWarn = Hex(0xb45318);
    static readonly Color TelegraphDangerBg = Hex(0xf2d4cc);
    static readonly Color GoldPaper = Hex(0xe5b449);
    static readonly Color DamageYellow = Hex(0xffdf68);
    static readonly Color DamageOutline = Hex(0x6e2418);
    static readonly Color AttackBtnFill = Hex(0x6ea34e);
    static readonly Color AttackBtnBorder = Hex(0x3f6429);
    static readonly Color ShuffleBtnFill = Hex(0x8864a8);
    static readonly Color ShuffleBtnBorder = Hex(0x4f3668);
    static readonly Color MenuBtnFill = Hex(0xe8dcc4);
    static readonly Color DangerBtnFill = Hex(0xc4473a);
    static readonly Color DangerBtnBorder = Hex(0x75231b);
    static readonly Color NightBgPaper = Hex(0x3d4258);
    static readonly Color NightArenaTint = Hex(0x687298);
    static readonly Color NightTextCream = Hex(0xf4ecdc);
    static readonly Color NightSubCream = Hex(0xd6cde2);

    static readonly string[] EnemyAttackNames = { "Cakar", "Pukul", "Hantam" };
    static readonly float[] ParallaxLayerPx = { 0f, 2f, 4f, 6f, 10f };

    [Header("Paper Character Prefabs (wired by PaperAssetBuilder)")]
    [SerializeField] GameObject heroPaperPrefab;
    [SerializeField] GameObject tuyulPaperPrefab;
    [SerializeField] GameObject genderuwoPaperPrefab;
    [SerializeField] GameObject butoPaperPrefab;

    [Header("Battle Arena 5 Paper Layers (bg_1_langit .. bg_5_depan)")]
    [SerializeField] Sprite[] arenaLayerSprites = new Sprite[5];

    HashSet<string> dictionary;
    Battle battle;
    readonly List<int> picks = new List<int>();
    bool busy;
    int screenState; // 0 = Title, 1 = Battle, 2 = Result

    Font fontBold, fontRegular;
    Texture2D paperTileTex;
    Sprite square, circle, paperCardSprite, paperCardFlatSprite, paperBarSprite;
    Sprite ribbonTailLeftSprite, ribbonTailRightSprite;
    Sprite fireFlameSprite, healLeafSprite, padlockIconSprite, kerisIconSprite, gongIconSprite, dashedSlotSprite;
    Sprite starPaperSprite, moonPaperSprite;

    RectTransform safeRoot, arenaRect, arenaCharsLayer, arenaFxLayer;
    RectTransform heroAnchor, enemyAnchor, reactionBubble, bannerRect, wordRowRect;
    readonly RectTransform[] battleBgLayers = new RectTransform[5];
    readonly RectTransform[] titleBgLayers = new RectTransform[5];
    readonly Image[] resultBgLayers = new Image[5];
    readonly RectTransform[] resultBgLayerRts = new RectTransform[5];

    GameObject titlePanel, battlePanel, resultPanel, pausePanel;
    GameObject winVisuals, loseVisuals, loseTipsBox;
    RawImage fullPaperBg, resultPaperBg;
    Image playerBarFill, enemyBarFill, flashOverlay, intentPanelBg;
    Image resultRibbonBody, resultRibbonTailL, resultRibbonTailR;
    Text playerHpLabel, stageLabel, enemyHpLabel, intentNameText, intentAtkText, intentTelegraphText;
    Text wordDisplayText, formulaText, damagePreviewText, logText, reactionText, bannerText;
    Text titleRecordText, resultTitleText, resultSubText, resultStatsLeft, resultStatsRight, resultRecordText, resultRetryLabel, loseTipText;
    Button undoButton, attackButton, shuffleButton;
    CanvasGroup attackGroup;

    // Live PaperPuppets (Title, Battle, Result)
    PaperPuppet titleHeroPuppet, titleTuyulPuppet;
    PaperPuppet heroPuppet;
    PaperPuppet activeEnemyPuppet;
    readonly PaperPuppet[] enemyPuppets = new PaperPuppet[3];
    PaperPuppet resultHeroPuppet;

    // 4x4 Paper Letter Tiles
    readonly Button[] tiles = new Button[Battle.Size];
    readonly Image[] tileFaces = new Image[Battle.Size];
    readonly Image[] tileShadows = new Image[Battle.Size];
    readonly Image[] tileSpecialIcons = new Image[Battle.Size];
    readonly Text[] tileLetters = new Text[Battle.Size];
    readonly Text[] tileValues = new Text[Battle.Size];
    readonly Text[] tileBadges = new Text[Battle.Size];
    readonly CanvasGroup[] tileGroups = new CanvasGroup[Battle.Size];
    readonly Vector2[] tileHomePos = new Vector2[Battle.Size];

    float playerFill = 1f, enemyFill = 1f;
    float parallaxValue, parallaxTarget;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;
    float lastArenaWidth = -1f, lastTitleWidth = -1f, lastResultWidth = -1f;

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
        EnsurePaperAssetsLoaded();
        BuildProceduralPaperAssets();
        BuildUi();
        ShowTitle();
    }

    void EnsurePaperAssetsLoaded()
    {
#if UNITY_EDITOR
        if (heroPaperPrefab == null)
            heroPaperPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Paper/Hero.prefab");
        if (tuyulPaperPrefab == null)
            tuyulPaperPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Paper/Tuyul.prefab");
        if (genderuwoPaperPrefab == null)
            genderuwoPaperPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Paper/Genderuwo.prefab");
        if (butoPaperPrefab == null)
            butoPaperPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Paper/Buto.prefab");

        if (arenaLayerSprites == null || arenaLayerSprites.Length < 5)
            arenaLayerSprites = new Sprite[5];
        string[] names = { "bg_1_langit.png", "bg_2_gunung.png", "bg_3_bukit.png", "bg_4_tanah.png", "bg_5_depan.png" };
        for (int i = 0; i < 5; i++)
        {
            if (arenaLayerSprites[i] == null)
                arenaLayerSprites[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/Paper/Arena/" + names[i]);
        }
#endif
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
        if (titleHeroPuppet != null) titleHeroPuppet.ResetToStandby();
        if (titleTuyulPuppet != null) titleTuyulPuppet.ResetToStandby();
        UpdateTitleRecord();
        LayoutArenaLayers(titleBgLayers, titlePanel.GetComponent<RectTransform>(), ref lastTitleWidth, 1.0f);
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

        battle = new Battle(dictionary, System.Environment.TickCount);
        picks.Clear();
        playerFill = 1f;
        enemyFill = 1f;
        parallaxValue = 0f;
        parallaxTarget = 0f;
        bannerRect.gameObject.SetActive(false);
        reactionBubble.gameObject.SetActive(false);

        if (heroPuppet != null) heroPuppet.ResetToStandby();
        ActivateEnemyPuppet(0);
        RefreshBattleUi();
        for (int i = 0; i < Battle.Size; i++)
            StartCoroutine(DropBounceTile(i, i * 0.018f));
    }

    void ShowResult(bool won)
    {
        screenState = 2;
        busy = false;
        pausePanel.SetActive(false);

        bool newRecord = SaveRecords(won);
        resultPanel.SetActive(true);
        winVisuals.SetActive(won);
        loseVisuals.SetActive(!won);
        loseTipsBox.SetActive(!won);

        resultPaperBg.color = won ? PaperBgCream : NightBgPaper;
        Color layerTint = won ? Color.white : NightArenaTint;
        for (int i = 0; i < resultBgLayers.Length; i++)
            if (resultBgLayers[i] != null) resultBgLayers[i].color = layerTint;

        resultRibbonBody.color = won ? PaperCard : Hex(0x514764);
        resultRibbonTailL.color = won ? RibbonTailRed : RibbonTailNight;
        resultRibbonTailR.color = won ? RibbonTailRed : RibbonTailNight;

        if (resultHeroPuppet != null)
        {
            resultHeroPuppet.ResetToStandby();
            if (won) resultHeroPuppet.Special(true);
            else resultHeroPuppet.Defeat(true);
        }

        if (won)
        {
            resultTitleText.text = "MENANG!";
            resultTitleText.color = PaperInk;
            resultSubText.text = "Bab 1 Jawa selesai! Semua makhluk folklor takluk.";
            resultSubText.color = PaperInk;
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, 118f);
            resultRetryLabel.text = "Main lagi";
            resultRecordText.color = PaperInk;
        }
        else
        {
            string enemyName = battle.Current != null ? battle.Current.Name : "Musuh";
            int stageNum = Mathf.Min(battle.EnemyIndex + 1, battle.Enemies.Count);
            resultTitleText.text = "Yah, kalah...";
            resultTitleText.color = NightTextCream;
            int remHp = battle.Current != null ? Mathf.Max(0, battle.Current.Hp) : 0;
            resultSubText.text = $"{enemyName} ({stageNum}/3) tinggal {remHp} HP lagi!";
            resultSubText.color = NightSubCream;
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, 200f);
            loseTipText.text = TipForEnemy(battle.EnemyIndex);
            resultRetryLabel.text = "Coba lagi";
            resultRecordText.color = GoldPaper;
        }

        string longest = string.IsNullOrEmpty(battle.LongestWord) ? "-" : battle.LongestWord;
        resultStatsLeft.text = "Jumlah kata\nKata terpanjang\nDamage terbesar\nTotal damage\nJumlah giliran";
        resultStatsRight.text = $"{battle.WordsPlayed}\n{longest}\n{battle.BestHit}\n{battle.TotalDamage}\n{battle.Turns}";

        int bestDmg = PlayerPrefs.GetInt(PrefBestDamage, 0);
        int bestTurns = PlayerPrefs.GetInt(PrefBestWinTurns, 0);
        string tag = newRecord ? "REKOR BARU!  " : "";
        string turnPart = bestTurns > 0 ? $"  |  Tercepat: {bestTurns} giliran" : "";
        resultRecordText.text = $"{tag}Rekor: {bestDmg} damage{turnPart}";
        LayoutArenaLayers(resultBgLayerRts, resultPanel.GetComponent<RectTransform>(), ref lastResultWidth, 1.0f);
    }

    // Editor verification helper so automated tests can inspect Title, Battle, Win, Lose, and Enemy poses cleanly.
    public void DebugShowScreen(string mode)
    {
        if (mode == "title") { ShowTitle(); return; }
        if (battle == null) battle = new Battle(dictionary, 42);
        if (mode == "battle")
        {
            StartStage();
            // Seed a clear readable board with 1 fire tile & 1 heal tile for visual inspection
            battle.Board[5].Kind = TileKind.Fire;
            battle.Board[10].Kind = TileKind.Heal;
            picks.Clear();
            RefreshBattleUi();
            return;
        }
        if (mode == "battle_genderuwo")
        {
            StartStage();
            battle.EnemyIndex = 1;
            battle.Board[2].Locked = true;
            battle.Board[9].Locked = true;
            battle.Board[6].Kind = TileKind.Fire;
            ActivateEnemyPuppet(1);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Special(true);
            RefreshBattleUi();
            return;
        }
        if (mode == "battle_buto")
        {
            StartStage();
            battle.EnemyIndex = 2;
            battle.Current.Next = EnemyAction.Smash;
            ActivateEnemyPuppet(2);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Special(true);
            RefreshBattleUi();
            return;
        }
        if (mode == "win")
        {
            battle.WordsPlayed = 11;
            battle.LongestWord = "NUSANTARA";
            battle.BestHit = 38;
            battle.TotalDamage = 224;
            battle.Turns = 13;
            titlePanel.SetActive(false);
            battlePanel.SetActive(false);
            ShowResult(true);
            return;
        }
        if (mode == "lose")
        {
            battle.EnemyIndex = 1;
            battle.Current.Hp = 24;
            battle.PlayerHp = 0;
            battle.WordsPlayed = 7;
            battle.LongestWord = "CANDA";
            battle.BestHit = 18;
            battle.TotalDamage = 86;
            battle.Turns = 9;
            titlePanel.SetActive(false);
            battlePanel.SetActive(false);
            ShowResult(false);
        }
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
            titleRecordText.text = "Bab 1: Jawa  ·  3 Pertarungan";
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
            StartCoroutine(Pop(tiles[i].transform, 0.93f));
            RefreshBattleUi();
            return;
        }
        if (!battle.CanPick(i)) return;
        picks.Add(i);
        StartCoroutine(Pop(tiles[i].transform, 1.09f));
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
        EnemyAction enemyAct = battle.LastEnemyAction;

        if (heroPuppet != null) heroPuppet.Attack();
        StartCoroutine(ParallaxPulse(1f, 0.34f));

        if (usedLetters.Count >= 5)
            StartCoroutine(ShowReaction(usedLetters.Count >= 6 ? "Luar biasa!" : "Mantap!"));

        for (int i = 0; i < usedIndices.Count; i++)
            StartCoroutine(FlyLetter(usedLetters[i], tiles[usedIndices[i]].GetComponent<RectTransform>(), i * 0.045f));

        yield return new WaitForSeconds(0.25f);

        if (activeEnemyPuppet != null) activeEnemyPuppet.Hit();
        StartCoroutine(ParallaxShake(0.85f, 0.24f));
        StartCoroutine(FloatDamage("-" + dealt, DamageYellow, DamageOutline, enemyAnchor, 68 + Mathf.Min(dealt, 22)));

        if (heal > 0)
            StartCoroutine(FloatDamage("+" + heal, HeroHpFill, PaperInk, heroAnchor, 50));

        RefreshBattleUi();
        foreach (int idx in usedIndices)
            StartCoroutine(DropBounceTile(idx, 0.04f));

        if (!string.IsNullOrEmpty(defeated))
        {
            if (activeEnemyPuppet != null) activeEnemyPuppet.Defeat(false);
            string msg = interHeal > 0 ? $"{defeated} kalah! (+{interHeal} HP)" : $"{defeated} kalah!";
            bannerText.text = msg;
            bannerRect.gameObject.SetActive(true);
            StartCoroutine(Pop(bannerRect, 1.12f));

            if (interHeal > 0)
                StartCoroutine(FloatDamage("+" + interHeal, HeroHpFill, PaperInk, heroAnchor, 52));

            yield return new WaitForSeconds(1.05f);
            bannerRect.gameObject.SetActive(false);

            if (battle.Won)
            {
                if (heroPuppet != null) heroPuppet.Special(true);
                yield return new WaitForSeconds(0.45f);
                ShowResult(true);
                yield break;
            }

            enemyFill = 1f;
            ActivateEnemyPuppet(battle.EnemyIndex);
            RefreshBattleUi();
            yield return StartCoroutine(SlideInEnemy());
            busy = false;
            SetControlsInteractable(true);
            yield break;
        }

        if (enemyActed)
        {
            yield return new WaitForSeconds(0.30f);
            yield return StartCoroutine(PlayEnemyActionRoutine(enemyAct, enemyDmg));
        }

        if (battle.Lost)
        {
            if (heroPuppet != null) heroPuppet.Defeat(false);
            yield return new WaitForSeconds(0.85f);
            ShowResult(false);
            yield break;
        }

        SyncEnemyTelegraphPose();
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
            yield return StartCoroutine(PlayEnemyActionRoutine(battle.LastEnemyAction, battle.LastEnemyDamage));

        if (battle.Lost)
        {
            if (heroPuppet != null) heroPuppet.Defeat(false);
            yield return new WaitForSeconds(0.85f);
            ShowResult(false);
            yield break;
        }

        SyncEnemyTelegraphPose();
        busy = false;
        SetControlsInteractable(true);
    }

    IEnumerator PlayEnemyActionRoutine(EnemyAction act, int enemyDmg)
    {
        bool isSpecialMove = act == EnemyAction.Steal || act == EnemyAction.Lock || act == EnemyAction.Charge;
        if (activeEnemyPuppet != null)
        {
            if (isSpecialMove) activeEnemyPuppet.Special(false);
            else activeEnemyPuppet.Attack();
        }
        StartCoroutine(ParallaxPulse(-1f, 0.34f));

        yield return new WaitForSeconds(0.20f);

        if (enemyDmg > 0)
        {
            if (heroPuppet != null) heroPuppet.Hit();
            StartCoroutine(ParallaxShake(1.0f, 0.28f));
            StartCoroutine(FlashRed());
            StartCoroutine(FloatDamage("-" + enemyDmg, EnemyHpFill, DamageOutline, heroAnchor, 58));
        }

        RefreshBattleUi();
        yield return new WaitForSeconds(isSpecialMove ? 0.38f : 0.24f);
    }

    void ActivateEnemyPuppet(int enemyIdx)
    {
        int clamped = Mathf.Clamp(enemyIdx, 0, enemyPuppets.Length - 1);
        for (int i = 0; i < enemyPuppets.Length; i++)
        {
            if (enemyPuppets[i] != null)
                enemyPuppets[i].gameObject.SetActive(i == clamped);
        }
        activeEnemyPuppet = enemyPuppets[clamped];
        if (activeEnemyPuppet != null)
        {
            activeEnemyPuppet.ResetToStandby();
            SyncEnemyTelegraphPose();
        }
    }

    void SyncEnemyTelegraphPose()
    {
        if (activeEnemyPuppet == null || battle == null || battle.Current == null) return;
        var e = battle.Current;
        bool telegraphUrgent = e.Next != EnemyAction.Attack || Battle.TurnsUntilAbility(e) <= 1;
        activeEnemyPuppet.SetTelegraphPose(telegraphUrgent);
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

            Color face = PaperTile;
            Color letterCol = PaperInk;
            Color valCol = PaperInkSoft;
            Sprite iconSp = null;
            Color iconCol = Color.white;

            if (t.Locked)
            {
                face = PaperTileLocked;
                letterCol = new Color(0.95f, 0.91f, 0.84f, 0.45f);
                iconSp = padlockIconSprite;
            }
            else if (picked)
            {
                face = PaperTilePicked;
            }
            else if (t.Kind == TileKind.Fire && !t.Empty)
            {
                face = PaperTileFire;
                letterCol = PaperCard;
                valCol = PaperCard;
                iconSp = fireFlameSprite;
            }
            else if (t.Kind == TileKind.Heal && !t.Empty)
            {
                face = PaperTileHeal;
                letterCol = PaperCard;
                valCol = PaperCard;
                iconSp = healLeafSprite;
            }

            tileFaces[i].color = face;
            tileShadows[i].color = t.Empty ? new Color(PaperShadow.r, PaperShadow.g, PaperShadow.b, 0.12f) : PaperShadow;

            // Lift picked paper tile slightly up-left like a selected card!
            var faceRt = tileFaces[i].rectTransform;
            Vector2 lift = picked ? new Vector2(-2f, 5f) : Vector2.zero;
            faceRt.offsetMin = lift;
            faceRt.offsetMax = lift;

            if (tileSpecialIcons[i] != null)
            {
                bool showIcon = iconSp != null && !t.Empty;
                tileSpecialIcons[i].gameObject.SetActive(showIcon);
                if (showIcon)
                {
                    tileSpecialIcons[i].sprite = iconSp;
                    tileSpecialIcons[i].color = iconCol;
                    var irt = tileSpecialIcons[i].rectTransform;
                    if (t.Locked)
                    {
                        irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.5f);
                        irt.anchoredPosition = Vector2.zero;
                        irt.sizeDelta = new Vector2(88f, 96f);
                    }
                    else
                    {
                        irt.anchorMin = irt.anchorMax = new Vector2(0f, 1f);
                        irt.anchoredPosition = new Vector2(28f, -28f);
                        irt.sizeDelta = new Vector2(40f, 44f);
                    }
                }
            }

            tileGroups[i].alpha = t.Empty ? 0.28f : 1f;
            tileLetters[i].text = t.Empty || t.Locked ? "" : char.ToUpper(t.Letter).ToString();
            tileLetters[i].color = letterCol;
            tileValues[i].text = t.Empty || t.Locked ? "" : Battle.LetterValue(t.Letter).ToString();
            tileValues[i].color = valCol;

            if (picked) { tileBadges[i].text = (pickOrder + 1).ToString(); tileBadges[i].color = PaperInk; }
            else if (t.Kind == TileKind.Fire && !t.Empty && !t.Locked) { tileBadges[i].text = ""; }
            else if (t.Kind == TileKind.Heal && !t.Empty && !t.Locked) { tileBadges[i].text = ""; }
            else { tileBadges[i].text = ""; }
        }

        string rawWord = battle.WordOf(picks);
        string wordUpper = rawWord.ToUpper();
        bool valid = picks.Count >= Battle.MinWordLength && dictionary.Contains(rawWord);

        if (picks.Count == 0)
        {
            wordDisplayText.text = "Ketuk huruf untuk menyusun kata";
            wordDisplayText.fontSize = 31;
            wordDisplayText.color = PaperInkSoft;
            formulaText.text = "";
            damagePreviewText.text = "";
            formulaText.gameObject.SetActive(false);
            damagePreviewText.gameObject.SetActive(false);
        }
        else
        {
            wordDisplayText.text = wordUpper;
            wordDisplayText.fontSize = wordUpper.Length > 8 ? 44 : 56;
            wordDisplayText.color = valid ? PaperInk : PaperInkSoft;
            formulaText.gameObject.SetActive(true);
            damagePreviewText.gameObject.SetActive(valid);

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
        attackGroup.alpha = valid ? 1f : 0.55f;
        logText.text = battle.Log;
    }

    void UpdateTelegraphLabel(Enemy e)
    {
        int rem = Battle.TurnsUntilAbility(e);
        if (e.Next == EnemyAction.Smash)
        {
            intentTelegraphText.text = $"AWAS: Hantam {e.Attack * 3}!";
            intentTelegraphText.color = EnemyHpText;
            intentPanelBg.color = TelegraphDangerBg;
            return;
        }

        intentPanelBg.color = PaperCard;
        intentTelegraphText.color = rem <= 1 ? EnemyHpText : TelegraphWarn;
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

        if (screenState == 0)
        {
            LayoutArenaLayers(titleBgLayers, titlePanel.GetComponent<RectTransform>(), ref lastTitleWidth, 1.0f);
            return;
        }

        if (screenState == 2)
        {
            LayoutArenaLayers(resultBgLayerRts, resultPanel.GetComponent<RectTransform>(), ref lastResultWidth, 1.0f);
            return;
        }

        if (screenState != 1 || battle == null) return;

        LayoutArenaLayers(battleBgLayers, arenaRect, ref lastArenaWidth, 1.0f);
        UpdateBattleParallax();

        var e = battle.Current;
        float targetPlayer = battle.PlayerHp / (float)Battle.PlayerMaxHp;
        float targetEnemy = e == null ? 0f : Mathf.Max(0, e.Hp) / (float)e.MaxHp;
        playerFill = Mathf.MoveTowards(playerFill, targetPlayer, Time.deltaTime * 2.2f);
        enemyFill = Mathf.MoveTowards(enemyFill, targetEnemy, Time.deltaTime * 2.2f);
        playerBarFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(playerFill), 1f);
        enemyBarFill.rectTransform.anchorMin = new Vector2(1f - Mathf.Clamp01(enemyFill), 0f);

        if (e != null && intentTelegraphText != null)
        {
            bool urgent = Battle.TurnsUntilAbility(e) <= 1 || e.Next != EnemyAction.Attack;
            float amp = urgent ? 0.05f : 0.025f;
            float freq = urgent ? 5.6f : 3.6f;
            float s = 1f + amp * Mathf.Sin(Time.time * freq);
            intentTelegraphText.rectTransform.localScale = new Vector3(s, s, 1f);
        }
    }

    void UpdateBattleParallax()
    {
        parallaxValue = Mathf.MoveTowards(parallaxValue, parallaxTarget, Time.deltaTime * 6.5f);
        for (int i = 1; i < battleBgLayers.Length; i++)
        {
            if (battleBgLayers[i] == null) continue;
            var pos = battleBgLayers[i].anchoredPosition;
            pos.x = parallaxValue * ParallaxLayerPx[i];
            battleBgLayers[i].anchoredPosition = pos;
        }
        if (arenaCharsLayer != null)
        {
            var cpos = arenaCharsLayer.anchoredPosition;
            cpos.x = parallaxValue * 6.5f;
            arenaCharsLayer.anchoredPosition = cpos;
        }
    }

    IEnumerator ParallaxPulse(float dir, float duration)
    {
        for (float k = 0f; k < 1f; k += Time.deltaTime / duration)
        {
            parallaxTarget = dir * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
            yield return null;
        }
        parallaxTarget = 0f;
    }

    IEnumerator ParallaxShake(float strength, float duration)
    {
        for (float k = 0f; k < 1f; k += Time.deltaTime / duration)
        {
            float damp = 1f - Mathf.Clamp01(k);
            parallaxTarget = Mathf.Sin(k * 28f) * strength * damp;
            yield return null;
        }
        parallaxTarget = 0f;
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

    // Keep 5-layer arena background strictly 1080:720 (3:2) anchored to BOTTOM so shorter arenas crop sky from top!
    void LayoutArenaLayers(RectTransform[] layers, RectTransform container, ref float cachedW, float extraScale)
    {
        if (container == null || layers == null) return;
        float w = container.rect.width;
        if (w <= 1f || Mathf.Abs(w - cachedW) < 0.5f) return;
        cachedW = w;

        // Add +28px horizontal bleed so ±10px parallax never reveals edges
        float layerW = (w + 28f) * extraScale;
        float layerH = layerW * (720f / 1080f);
        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;
            layers[i].sizeDelta = new Vector2(layerW, layerH);
        }

        // Keep feet grounded neatly at ~10% from bottom of the 1080x720 artwork so tall Bosses (Buto jurus) never clip at top
        if (layers == battleBgLayers && heroAnchor != null && enemyAnchor != null)
        {
            float footY = Mathf.Round(layerH * 0.105f);
            heroAnchor.anchoredPosition = new Vector2(0f, footY);
            enemyAnchor.anchoredPosition = new Vector2(0f, footY);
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
        rt.anchoredPosition = target + new Vector2(0f, 64f);
        rt.localScale = Vector3.one * 0.88f;
        if (delay > 0f) yield return new WaitForSeconds(delay);

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.24f)
        {
            float ease = EaseOutBack(Mathf.Clamp01(k));
            rt.anchoredPosition = Vector2.LerpUnclamped(target + new Vector2(0f, 64f), target, ease);
            float s = Mathf.LerpUnclamped(0.88f, 1f, ease);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        rt.anchoredPosition = target;
        rt.localScale = Vector3.one;
    }

    IEnumerator FlyLetter(char letter, RectTransform fromTile, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        var chip = MakePaperBox(safeRoot, PaperTile, PaperBorder, 14f, 4f, -6f);
        chip.raycastTarget = false;
        var rt = chip.transform.parent.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(82f, 82f);
        var txt = MakeText(chip.rectTransform, letter.ToString(), 48, PaperInk, true);
        Stretch(txt.rectTransform);

        Vector3 startWorld = fromTile.position;
        Vector3 endWorld = enemyAnchor.position + new Vector3(0f, 140f, 0f);
        Vector3 midWorld = (startWorld + endWorld) * 0.5f + new Vector3(0f, 120f, 0f);

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.24f)
        {
            float t = Mathf.Clamp01(k);
            Vector3 p1 = Vector3.Lerp(startWorld, midWorld, t);
            Vector3 p2 = Vector3.Lerp(midWorld, endWorld, t);
            rt.position = Vector3.Lerp(p1, p2, t);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-16f, 22f, t));
            float s = Mathf.Lerp(1.04f, 0.48f, t * t);
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        Destroy(rt.gameObject);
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
        if (activeEnemyPuppet == null) yield break;
        var rt = activeEnemyPuppet.GetComponent<RectTransform>();
        Vector2 home = Vector2.zero;
        Vector2 start = new Vector2(360f, 0f);
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.34f)
        {
            float t = EaseOutBack(Mathf.Clamp01(k));
            rt.anchoredPosition = Vector2.LerpUnclamped(start, home, t);
            yield return null;
        }
        rt.anchoredPosition = home;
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
        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.28f)
        {
            flashOverlay.color = new Color(0.78f, 0.24f, 0.18f, 0.24f * (1f - k));
            yield return null;
        }
        flashOverlay.color = Color.clear;
    }

    IEnumerator FloatDamage(string label, Color fillCol, Color outlineCol, RectTransform anchor, int fontSize)
    {
        var txt = MakeText(arenaFxLayer, label, fontSize, fillCol, true);
        var ol = txt.gameObject.AddComponent<Outline>();
        ol.effectColor = outlineCol;
        ol.effectDistance = new Vector2(3.5f, -3.5f);
        var rt = txt.rectTransform;
        rt.sizeDelta = new Vector2(280f, 120f);
        rt.position = anchor.position + new Vector3(0f, 220f, 0f);
        Vector2 start = rt.anchoredPosition;

        for (float k = 0f; k < 1f; k += Time.deltaTime / 0.72f)
        {
            float t = Mathf.Clamp01(k);
            float pop = t < 0.2f ? Mathf.Lerp(0.5f, 1.3f, t / 0.2f) : Mathf.Lerp(1.3f, 1f, (t - 0.2f) / 0.8f);
            rt.localScale = new Vector3(pop, pop, 1f);
            rt.anchoredPosition = start + new Vector2(0f, 105f * t);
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

    // ------------------------------------------------------------------------
    // PROCEDURAL PAPER TEXTURES & ICONS (created ONCE at Start — zero per-frame alloc)
    // ------------------------------------------------------------------------

    void BuildProceduralPaperAssets()
    {
        var fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontBold = Resources.Load<Font>("Fonts/Baloo2-ExtraBold") ?? fallback;
        fontRegular = Resources.Load<Font>("Fonts/Baloo2-SemiBold") ?? fontBold;

        paperTileTex = MakePaperTileTexture(256);
        square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        circle = MakeCircleSprite(64);
        paperCardSprite = MakePaperCardSprite(128, 22, true);
        paperCardFlatSprite = MakePaperCardSprite(96, 18, false);
        paperBarSprite = MakePaperCardSprite(64, 10, true);
        ribbonTailLeftSprite = MakeRibbonTailSprite(64, 96, true);
        ribbonTailRightSprite = MakeRibbonTailSprite(64, 96, false);
        fireFlameSprite = MakePaperFlameSprite(64);
        healLeafSprite = MakePaperLeafSprite(64);
        padlockIconSprite = MakePaperPadlockSprite(96);
        kerisIconSprite = MakeKerisPaperIcon(64);
        gongIconSprite = MakeGongPaperIcon(64);
        dashedSlotSprite = MakeDashedPaperSlot(192, 72, 18);
        starPaperSprite = MakePaperStarSprite(96);
        moonPaperSprite = MakePaperMoonSprite(96);
    }

    // ------------------------------------------------------------------------
    // UI CONSTRUCTION (Title, Battle, Result, Pause)
    // ------------------------------------------------------------------------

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

        // Warm textured cream paper backdrop (#efe6d4) replacing old dark blue
        fullPaperBg = MakeTiledPaperBg(canvasGo.transform, "PaperBackdrop", PaperBgCream);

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

        // Full textured paper sky filling from bottom tray all the way to the top edge (zero seam!)
        var skyFill = MakeTiledPaperBg(titlePanel.transform, "TitleSkyPaper", Hex(0xa2c9d9));
        skyFill.rectTransform.anchorMin = new Vector2(0f, 0.25f);
        skyFill.rectTransform.anchorMax = new Vector2(1f, 1f);
        skyFill.rectTransform.offsetMin = Vector2.zero;
        skyFill.rectTransform.offsetMax = Vector2.zero;

        // Paper diorama box from tray up to top edge (bg_1_langit stretches smoothly to top while bg_2..5 stay 3:2!)
        var dioramaHolder = new GameObject("TitleDiorama", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
        dioramaHolder.SetParent(titlePanel.transform, false);
        dioramaHolder.anchorMin = new Vector2(0f, 0.25f);
        dioramaHolder.anchorMax = new Vector2(1f, 1f);
        dioramaHolder.offsetMin = Vector2.zero;
        dioramaHolder.offsetMax = Vector2.zero;

        // Layer 1 (sky) stretched cleanly to top of screen so there is zero seam; Layers 2..4 keep exact 3:2 aspect!
        var titleSkyLayer = MakeImage(dioramaHolder, arenaLayerSprites != null && arenaLayerSprites.Length > 0 ? arenaLayerSprites[0] : square, Color.white);
        titleSkyLayer.name = "BgLayer_1_StretchedSky";
        titleSkyLayer.raycastTarget = false;
        Stretch(titleSkyLayer.rectTransform);
        titleBgLayers[0] = null;
        for (int i = 1; i < 4; i++)
            titleBgLayers[i] = CreateArenaLayer(dioramaHolder, i, Color.white);

        // Title characters: Hero left (27%), Tuyul right (73%) standing on sand/grass ground!
        var titleHeroAnchor = MakeGroundAnchor(dioramaHolder, "TitleHeroAnchor", 0.27f, 108f);
        titleHeroPuppet = InstantiatePaperPuppet(heroPaperPrefab, titleHeroAnchor, 1.05f);

        var titleTuyulAnchor = MakeGroundAnchor(dioramaHolder, "TitleTuyulAnchor", 0.73f, 108f);
        titleTuyulPuppet = InstantiatePaperPuppet(tuyulPaperPrefab, titleTuyulAnchor, 1.05f);

        // Layer 5 (foreground palms) IN FRONT of characters!
        titleBgLayers[4] = CreateArenaLayer(dioramaHolder, 4, Color.white);

        // Bottom warm paper tray for CTA button & record card
        var trayShadow = MakeImage(titlePanel.transform, square, PaperShadow);
        trayShadow.raycastTarget = false;
        trayShadow.rectTransform.anchorMin = new Vector2(0f, 0f);
        trayShadow.rectTransform.anchorMax = new Vector2(1f, 0.25f);
        trayShadow.rectTransform.offsetMin = new Vector2(0f, 0f);
        trayShadow.rectTransform.offsetMax = new Vector2(0f, 8f);

        var tray = MakeTiledPaperBg(titlePanel.transform, "TitleBottomTray", PaperBgCream);
        tray.rectTransform.anchorMin = new Vector2(0f, 0f);
        tray.rectTransform.anchorMax = new Vector2(1f, 0.25f);
        tray.rectTransform.offsetMin = Vector2.zero;
        tray.rectTransform.offsetMax = Vector2.zero;

        var trayEdge = MakeImage(tray.transform, square, PaperBorder);
        trayEdge.raycastTarget = false;
        trayEdge.rectTransform.anchorMin = new Vector2(0f, 1f);
        trayEdge.rectTransform.anchorMax = new Vector2(1f, 1f);
        trayEdge.rectTransform.pivot = new Vector2(0.5f, 1f);
        trayEdge.rectTransform.sizeDelta = new Vector2(0f, 4f);

        // Paper Ribbon Title Banner matching peta_bab1_jawa_mockup.png!
        var ribbon = BuildPaperRibbon(titlePanel.transform, 0f, 645f, 820f, 150f, PaperCard, RibbonTailRed);
        var titleTxt = MakeText(ribbon.body.transform, "Game Word Block", 68, PaperInk, true);
        Stretch(titleTxt.rectTransform, 14f);

        // Subtitle paper tag tucked beneath main ribbon
        var subCard = MakePaperBox(titlePanel.transform, PaperCardAlt, PaperBorder, 16f, 5f, -6f);
        subCard.raycastTarget = false;
        Place(subCard.transform.parent.GetComponent<RectTransform>(), 0f, 520f, 540f, 62f);
        var subTxt = MakeText(subCard.transform, "Penjaga Kata Nusantara", 31, PaperInk, true);
        Stretch(subTxt.rectTransform);

        // Tactile Paper "MAIN" button + record strip in bottom tray
        MakePaperButton(tray.transform, "MAIN", 0f, 82f, 840f, 134f, AttackBtnFill, AttackBtnBorder, Color.white, 56, StartStage);

        var recCard = MakePaperBox(tray.transform, PaperCard, PaperBorder, 16f, 4f, -6f);
        recCard.raycastTarget = false;
        Place(recCard.transform.parent.GetComponent<RectTransform>(), 0f, -66f, 840f, 70f);
        titleRecordText = MakeText(recCard.transform, "", 28, PaperInkSoft, true);
        Stretch(titleRecordText.rectTransform, 16f);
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
        vlg.spacing = 10f;
        vlg.padding = new RectOffset(0, 0, 8, 16);

        BuildTopBar(battlePanel.transform);
        BuildArena(battlePanel.transform);
        BuildMiddleSection(battlePanel.transform);
        BuildGridSection(battlePanel.transform);
        BuildBottomButtons(battlePanel.transform);
    }

    void BuildTopBar(Transform parent)
    {
        var barWrap = new GameObject("TopBarWrap", typeof(RectTransform));
        barWrap.transform.SetParent(parent, false);
        var le = barWrap.AddComponent<LayoutElement>();
        le.preferredHeight = 116f;
        le.minHeight = 108f;

        var barPad = barWrap.AddComponent<HorizontalLayoutGroup>();
        barPad.padding = new RectOffset(24, 24, 2, 2);
        barPad.childControlWidth = true;
        barPad.childControlHeight = true;

        var barCard = MakePaperBox(barWrap.transform, PaperCard, PaperBorder, 18f, 5f, -7f);

        var hlg = barCard.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(22, 22, 12, 12);
        hlg.spacing = 16f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandHeight = true;

        var leftCol = new GameObject("PlayerHpCol", typeof(RectTransform));
        leftCol.transform.SetParent(barCard.transform, false);
        leftCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var leftV = leftCol.AddComponent<VerticalLayoutGroup>();
        leftV.spacing = 6f;
        leftV.childControlWidth = true;
        leftV.childControlHeight = true;

        playerHpLabel = MakeText(leftCol.transform, "KAMU 100/100", 29, HeroHpText, true);
        playerHpLabel.alignment = TextAnchor.MiddleLeft;
        playerHpLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
        playerBarFill = MakePaperHpBar(leftCol.transform, HeroHpFill);

        stageLabel = MakeText(barCard.transform, "BAB 1 JAWA\n1 / 3", 27, PaperInk, true);
        stageLabel.lineSpacing = 0.95f;
        var centerLe = stageLabel.gameObject.AddComponent<LayoutElement>();
        centerLe.preferredWidth = 200f;
        centerLe.flexibleWidth = 0f;

        var rightCol = new GameObject("EnemyHpCol", typeof(RectTransform));
        rightCol.transform.SetParent(barCard.transform, false);
        rightCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var rightV = rightCol.AddComponent<VerticalLayoutGroup>();
        rightV.spacing = 6f;
        rightV.childControlWidth = true;
        rightV.childControlHeight = true;

        enemyHpLabel = MakeText(rightCol.transform, "TUYUL 40/40", 29, EnemyHpText, true);
        enemyHpLabel.alignment = TextAnchor.MiddleRight;
        enemyHpLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
        enemyBarFill = MakePaperHpBar(rightCol.transform, EnemyHpFill);
    }

    Image MakePaperHpBar(Transform parent, Color fillColor)
    {
        var track = MakeSlicedPaper(parent, paperBarSprite, HpTrackDark, 10f);
        track.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

        var fill = MakeSlicedPaper(track.transform, paperBarSprite, fillColor, 8f);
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
        le.preferredHeight = 504f;
        le.minHeight = 420f;
        le.flexibleHeight = 1f;

        // 5-Layer Paper Diorama: Layers 1..4 behind characters
        for (int i = 0; i < 4; i++)
            battleBgLayers[i] = CreateArenaLayer(arenaRect, i, Color.white);

        // Characters layer between bg_4_tanah and bg_5_depan (foreground palms stay IN FRONT!)
        arenaCharsLayer = new GameObject("CharactersLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        arenaCharsLayer.SetParent(arenaRect, false);
        Stretch(arenaCharsLayer);

        // Hero at x = 26%, Enemy at x = 74%, feet grounded neatly so even tall Buto jurus fits 100% inside arena
        heroAnchor = MakeGroundAnchor(arenaCharsLayer, "HeroAnchor", 0.26f, 78f);
        heroPuppet = InstantiatePaperPuppet(heroPaperPrefab, heroAnchor, 1.0f);

        enemyAnchor = MakeGroundAnchor(arenaCharsLayer, "EnemyAnchor", 0.74f, 78f);
        enemyPuppets[0] = InstantiatePaperPuppet(tuyulPaperPrefab, enemyAnchor, 1.0f);
        enemyPuppets[1] = InstantiatePaperPuppet(genderuwoPaperPrefab, enemyAnchor, 0.94f);
        enemyPuppets[2] = InstantiatePaperPuppet(butoPaperPrefab, enemyAnchor, 0.84f);
        for (int i = 0; i < enemyPuppets.Length; i++)
            if (enemyPuppets[i] != null) enemyPuppets[i].gameObject.SetActive(i == 0);
        activeEnemyPuppet = enemyPuppets[0];

        // Layer 5 (foreground coconut trees) IN FRONT of Hero & Enemy!
        battleBgLayers[4] = CreateArenaLayer(arenaRect, 4, Color.white);

        // Thin paper cut frame lines top & bottom of diorama window
        MakeDividerLine(arenaRect, true);
        MakeDividerLine(arenaRect, false);

        // FX Layer above Layer 5 (reaction bubble, floating damage, intermission ribbon)
        arenaFxLayer = new GameObject("ArenaFxLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        arenaFxLayer.SetParent(arenaRect, false);
        Stretch(arenaFxLayer);

        // Paper reaction speech tag above Hero
        var bubble = MakePaperBox(arenaFxLayer, PaperCard, PaperBorder, 18f, 5f, -6f);
        bubble.raycastTarget = false;
        reactionBubble = bubble.transform.parent.GetComponent<RectTransform>();
        Place(reactionBubble, -250f, 155f, 260f, 68f);
        reactionText = MakeText(bubble.transform, "Mantap!", 36, PaperInk, true);
        Stretch(reactionText.rectTransform);
        reactionBubble.gameObject.SetActive(false);

        // Intermission paper ribbon banner
        var interRibbon = BuildPaperRibbon(arenaFxLayer, 0f, 20f, 620f, 92f, PaperCard, RibbonTailRed);
        bannerRect = interRibbon.root;
        bannerText = MakeText(interRibbon.body.transform, "", 38, PaperInk, true);
        Stretch(bannerText.rectTransform);
        bannerRect.gameObject.SetActive(false);
    }

    RectTransform CreateArenaLayer(Transform parent, int idx, Color tint)
    {
        var img = MakeImage(parent, arenaLayerSprites != null && idx < arenaLayerSprites.Length ? arenaLayerSprites[idx] : square, tint);
        img.name = "BgLayer_" + (idx + 1);
        img.raycastTarget = false;
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1108f, 738f);
        return rt;
    }

    RectTransform MakeGroundAnchor(Transform parent, string name, float xNorm, float yFromBottom)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(xNorm, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, yFromBottom);
        rt.sizeDelta = new Vector2(10f, 10f);
        return rt;
    }

    PaperPuppet InstantiatePaperPuppet(GameObject prefab, RectTransform anchor, float scale)
    {
        if (prefab == null)
        {
            Debug.LogWarning("PaperPuppet prefab belum terpasang di BattleGame.");
            return null;
        }
        var go = Instantiate(prefab, anchor);
        go.name = prefab.name;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one * scale;
        var p = go.GetComponent<PaperPuppet>();
        if (p != null) p.EnsureHierarchy();
        return p;
    }

    void MakeDividerLine(Transform parent, bool top)
    {
        var line = MakeImage(parent, square, PaperBorder);
        line.raycastTarget = false;
        var rt = line.rectTransform;
        rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
        rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
        rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 4f);
    }

    void BuildMiddleSection(Transform parent)
    {
        var mid = new GameObject("MiddleSection", typeof(RectTransform));
        mid.transform.SetParent(parent, false);
        var vlg = mid.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 2, 4);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // Intent / enemy telegraph cardstock panel
        var intentWrap = MakePaperBox(mid.transform, PaperCard, PaperBorder, 16f, 5f, -7f);
        intentPanelBg = intentWrap;
        intentWrap.transform.parent.gameObject.AddComponent<LayoutElement>().preferredHeight = 70f;

        var intentH = intentWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
        intentH.padding = new RectOffset(24, 24, 8, 8);
        intentH.spacing = 14f;
        intentH.childControlWidth = true;
        intentH.childControlHeight = true;
        intentH.childForceExpandWidth = false;

        intentNameText = MakeText(intentWrap.transform, "TUYUL", 32, EnemyHpText, true);
        intentNameText.alignment = TextAnchor.MiddleLeft;
        intentNameText.gameObject.AddComponent<LayoutElement>().preferredWidth = 215f;

        intentAtkText = MakeText(intentWrap.transform, "Cakar 5", 30, PaperInk, false);
        intentAtkText.alignment = TextAnchor.MiddleLeft;
        intentAtkText.gameObject.AddComponent<LayoutElement>().preferredWidth = 175f;

        intentTelegraphText = MakeText(intentWrap.transform, "Curi huruf dalam 2", 30, TelegraphWarn, true);
        intentTelegraphText.alignment = TextAnchor.MiddleRight;
        intentTelegraphText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        // Word preview cardstock strip
        var wordCard = MakePaperBox(mid.transform, PaperCardAlt, PaperBorder, 16f, 4f, -6f);
        wordRowRect = wordCard.transform.parent.GetComponent<RectTransform>();
        wordRowRect.gameObject.AddComponent<LayoutElement>().preferredHeight = 78f;

        var wordH = wordCard.gameObject.AddComponent<HorizontalLayoutGroup>();
        wordH.padding = new RectOffset(20, 14, 6, 6);
        wordH.spacing = 12f;
        wordH.childAlignment = TextAnchor.MiddleCenter;
        wordH.childControlWidth = true;
        wordH.childControlHeight = true;
        wordH.childForceExpandWidth = false;

        wordDisplayText = MakeText(wordCard.transform, "", 54, PaperInk, true);
        wordDisplayText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        formulaText = MakeText(wordCard.transform, "", 29, PaperInkSoft, true);
        formulaText.gameObject.AddComponent<LayoutElement>().preferredWidth = 172f;

        damagePreviewText = MakeText(wordCard.transform, "", 52, EnemyHpText, true);
        damagePreviewText.gameObject.AddComponent<LayoutElement>().preferredWidth = 86f;

        undoButton = MakeInlinePaperButton(wordCard.transform, "Hapus", 122f, 58f, MenuBtnFill, PaperBorder, PaperInk, 25, OnUndo);

        logText = MakeText(mid.transform, "", 24, PaperInkSoft, false);
        logText.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

        // 3 Pusaka cardstock slots (static preview — out of TASK-004 gameplay scope)
        var pusakaRow = new GameObject("PusakaRow", typeof(RectTransform));
        pusakaRow.transform.SetParent(mid.transform, false);
        pusakaRow.AddComponent<LayoutElement>().preferredHeight = 72f;
        var pH = pusakaRow.AddComponent<HorizontalLayoutGroup>();
        pH.spacing = 16f;
        pH.childControlWidth = true;
        pH.childControlHeight = true;
        pH.childForceExpandWidth = true;

        BuildPusakaSlot(pusakaRow.transform, kerisIconSprite, "Keris", "Segera");
        BuildPusakaSlot(pusakaRow.transform, gongIconSprite, "Gong", "Segera");

        var emptySlot = MakeImage(pusakaRow.transform, dashedSlotSprite, PaperBorder);
        emptySlot.raycastTarget = false;
        var emptyLbl = MakeText(emptySlot.transform, "Pusaka 3", 24, PaperInkSoft, true);
        Stretch(emptyLbl.rectTransform);
    }

    void BuildPusakaSlot(Transform parent, Sprite iconSprite, string title, string subtitle)
    {
        var slot = MakePaperBox(parent, PaperCard, PaperBorder, 14f, 4f, -6f);
        slot.raycastTarget = false;

        var h = slot.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(14, 12, 8, 8);
        h.spacing = 10f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        var icon = MakeImage(slot.transform, iconSprite, Color.white);
        icon.raycastTarget = false;
        var ile = icon.gameObject.AddComponent<LayoutElement>();
        ile.preferredWidth = 48f;
        ile.preferredHeight = 48f;

        var txt = MakeText(slot.transform, $"{title}\n<color=#6c5038>{subtitle}</color>", 23, PaperInk, true);
        txt.supportRichText = true;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.lineSpacing = 0.90f;
        var tle = txt.gameObject.AddComponent<LayoutElement>();
        tle.flexibleWidth = 1f;
        tle.preferredHeight = 52f;
    }

    void BuildGridSection(Transform parent)
    {
        var holder = new GameObject("GridHolder", typeof(RectTransform));
        holder.transform.SetParent(parent, false);
        var le = holder.AddComponent<LayoutElement>();
        le.preferredHeight = 688f;
        le.minHeight = 678f;

        var boardRt = new GameObject("Board4x4", typeof(RectTransform)).GetComponent<RectTransform>();
        boardRt.SetParent(holder.transform, false);
        Place(boardRt, 0f, 0f, 764f, 676f);

        const float tileW = 176f, tileH = 154f, gap = 19f;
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

            // Stacked paper drop shadow to bottom-right (+5, -9 px)
            var shadow = MakeSlicedPaper(tileRoot.transform, paperCardFlatSprite, PaperShadow, 20f);
            shadow.raycastTarget = false;
            var sRt = shadow.rectTransform;
            sRt.anchorMin = Vector2.zero;
            sRt.anchorMax = Vector2.one;
            sRt.offsetMin = new Vector2(5f, -9f);
            sRt.offsetMax = new Vector2(5f, -9f);
            tileShadows[i] = shadow;

            // Thick cream cardstock tile with brown cut border & top-left highlight lip
            var face = MakeSlicedPaper(tileRoot.transform, paperCardSprite, PaperTile, 20f);
            Stretch(face.rectTransform);
            tileFaces[i] = face;

            var btn = tileRoot.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = face;
            btn.onClick.AddListener(() => OnTile(idx));
            tiles[i] = btn;

            // Cut-paper special icon (Fire flame / Heal leaf / Brass padlock)
            var spIcon = MakeImage(face.rectTransform, fireFlameSprite, Color.white);
            spIcon.raycastTarget = false;
            spIcon.preserveAspect = true;
            spIcon.gameObject.SetActive(false);
            tileSpecialIcons[i] = spIcon;

            var letterTxt = MakeText(face.rectTransform, "", 90, PaperInk, true);
            Stretch(letterTxt.rectTransform);
            tileLetters[i] = letterTxt;

            var valTxt = MakeText(face.rectTransform, "", 29, PaperInkSoft, true);
            valTxt.alignment = TextAnchor.LowerRight;
            Stretch(valTxt.rectTransform, 14f);
            tileValues[i] = valTxt;

            var badgeTxt = MakeText(face.rectTransform, "", 24, PaperInk, true);
            badgeTxt.alignment = TextAnchor.UpperLeft;
            Stretch(badgeTxt.rectTransform, 12f);
            tileBadges[i] = badgeTxt;
        }
    }

    void BuildBottomButtons(Transform parent)
    {
        var row = new GameObject("ActionButtons", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        row.AddComponent<LayoutElement>().preferredHeight = 122f;

        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(28, 28, 4, 8);
        hlg.spacing = 20f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        shuffleButton = MakeInlinePaperButton(row.transform, "Acak", 216f, 110f, ShuffleBtnFill, ShuffleBtnBorder, PaperCard, 40, OnShuffle);

        attackButton = MakeInlinePaperButton(row.transform, "SERANG!", 0f, 110f, AttackBtnFill, AttackBtnBorder, PaperCard, 52, OnAttack);
        attackButton.GetComponent<LayoutElement>().flexibleWidth = 1f;
        attackGroup = attackButton.gameObject.AddComponent<CanvasGroup>();

        var menuBtn = MakeInlinePaperButton(row.transform, "", 120f, 110f, MenuBtnFill, PaperBorder, PaperInk, 36, () => TogglePause(true));
        var menuFace = menuBtn.transform.Find("Face");
        for (int i = -1; i <= 1; i++)
        {
            var line = MakeImage(menuFace != null ? menuFace : menuBtn.transform, square, PaperInk);
            line.raycastTarget = false;
            Place(line.rectTransform, 0f, i * 19f, 48f, 8f);
        }
    }

    void BuildResultPanel()
    {
        var root = new GameObject("ResultPanel", typeof(RectTransform), typeof(RectMask2D));
        root.transform.SetParent(safeRoot, false);
        Stretch(root.GetComponent<RectTransform>());
        resultPanel = root;

        resultPaperBg = MakeTiledPaperBg(root.transform, "ResultPaperBg", PaperBgCream);

        // Top paper diorama header strip (anchorMin.y = 0.63 -> clean space below for subtitle & TIPS!)
        var topScene = new GameObject("ResultDiorama", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
        topScene.SetParent(root.transform, false);
        topScene.anchorMin = new Vector2(0f, 0.63f);
        topScene.anchorMax = new Vector2(1f, 1f);
        topScene.offsetMin = Vector2.zero;
        topScene.offsetMax = Vector2.zero;

        // Stretch Layer 1 sky cleanly to top edge so there is zero strip above the sky!
        var resSky = MakeImage(topScene, arenaLayerSprites != null && arenaLayerSprites.Length > 0 ? arenaLayerSprites[0] : square, Color.white);
        resSky.name = "ResBgLayer_1_Sky";
        resSky.raycastTarget = false;
        Stretch(resSky.rectTransform);
        resultBgLayers[0] = resSky;
        resultBgLayerRts[0] = null;

        for (int i = 1; i < 4; i++)
        {
            resultBgLayerRts[i] = CreateArenaLayer(topScene, i, Color.white);
            resultBgLayers[i] = resultBgLayerRts[i].GetComponent<Image>();
        }

        // Paper Hero centered in diorama (celebrating with keris up on Win, seated KO on Lose!)
        var resHeroAnchor = MakeGroundAnchor(topScene, "ResultHeroAnchor", 0.5f, 68f);
        resultHeroPuppet = InstantiatePaperPuppet(heroPaperPrefab, resHeroAnchor, 0.96f);

        resultBgLayerRts[4] = CreateArenaLayer(topScene, 4, Color.white);
        resultBgLayers[4] = resultBgLayerRts[4].GetComponent<Image>();
        MakeDividerLine(topScene, false);

        // Win decorative elements: 3 cut-paper gold stars
        winVisuals = new GameObject("WinVisuals", typeof(RectTransform));
        winVisuals.transform.SetParent(root.transform, false);
        Stretch(winVisuals.GetComponent<RectTransform>());
        BuildPaperStar(winVisuals.transform, -165f, 668f, 96f, -10f);
        BuildPaperStar(winVisuals.transform, 0f, 692f, 118f, 0f);
        BuildPaperStar(winVisuals.transform, 165f, 668f, 96f, 10f);

        // Lose decorative elements: night patch covering daytime sun + cut-paper cream crescent moon + paper stars
        loseVisuals = new GameObject("LoseVisuals", typeof(RectTransform));
        loseVisuals.transform.SetParent(root.transform, false);
        Stretch(loseVisuals.GetComponent<RectTransform>());

        var sunCover = MakeImage(loseVisuals.transform, circle, Hex(0x4b5c78));
        sunCover.raycastTarget = false;
        Place(sunCover.rectTransform, 286f, 825f, 220f, 220f);

        var moonShadow = MakeImage(loseVisuals.transform, moonPaperSprite, PaperShadow);
        moonShadow.raycastTarget = false;
        Place(moonShadow.rectTransform, 326f, 704f, 146f, 146f);
        var moon = MakeImage(loseVisuals.transform, moonPaperSprite, PaperCard);
        moon.raycastTarget = false;
        Place(moon.rectTransform, 320f, 712f, 146f, 146f);

        Vector2[] starDots = { new Vector2(-360, 770), new Vector2(-210, 825), new Vector2(115, 760), new Vector2(410, 580), new Vector2(-395, 580) };
        foreach (var p in starDots)
        {
            var dot = MakeImage(loseVisuals.transform, starPaperSprite, PaperCard);
            dot.raycastTarget = false;
            Place(dot.rectTransform, p.x, p.y, 26f, 26f);
        }

        // Paper Ribbon Title ("MENANG!" / "Yah, kalah...")
        var ribbon = BuildPaperRibbon(root.transform, 0f, 822f, 640f, 120f, PaperCard, RibbonTailRed);
        resultRibbonBody = ribbon.body;
        resultRibbonTailL = ribbon.tailL;
        resultRibbonTailR = ribbon.tailR;
        resultTitleText = MakeText(ribbon.body.transform, "MENANG!", 70, PaperInk, true);
        Stretch(resultTitleText.rectTransform, 12f);

        resultSubText = MakeText(root.transform, "", 32, PaperInk, true);
        Place(resultSubText.rectTransform, 0f, 118f, 920f, 64f);

        // Contextual paper TIPS card shown on Lose screen
        var tipCard = MakePaperBox(root.transform, PaperCard, PaperBorder, 18f, 6f, -8f);
        tipCard.raycastTarget = false;
        loseTipsBox = tipCard.transform.parent.gameObject;
        Place(tipCard.transform.parent.GetComponent<RectTransform>(), 0f, 80f, 880f, 146f);

        var tipHeader = MakeText(tipCard.transform, "TIPS", 27, TelegraphWarn, true);
        tipHeader.alignment = TextAnchor.UpperLeft;
        Stretch(tipHeader.rectTransform, 20f);

        loseTipText = MakeText(tipCard.transform, "", 27, PaperInk, false);
        loseTipText.alignment = TextAnchor.LowerLeft;
        var tipRt = loseTipText.rectTransform;
        tipRt.anchorMin = Vector2.zero;
        tipRt.anchorMax = Vector2.one;
        tipRt.offsetMin = new Vector2(22f, 16f);
        tipRt.offsetMax = new Vector2(-22f, -48f);

        // Two-column paper stats card
        var statsCard = MakePaperBox(root.transform, PaperCard, PaperBorder, 20f, 6f, -9f);
        Place(statsCard.transform.parent.GetComponent<RectTransform>(), 0f, -182f, 880f, 336f);

        resultStatsLeft = MakeText(statsCard.transform, "", 32, PaperInkSoft, false);
        resultStatsLeft.alignment = TextAnchor.MiddleLeft;
        resultStatsLeft.lineSpacing = 1.24f;
        var lRt = resultStatsLeft.rectTransform;
        lRt.anchorMin = new Vector2(0f, 0f); lRt.anchorMax = new Vector2(0.6f, 1f);
        lRt.offsetMin = new Vector2(36f, 18f); lRt.offsetMax = new Vector2(0f, -18f);

        resultStatsRight = MakeText(statsCard.transform, "", 34, PaperInk, true);
        resultStatsRight.alignment = TextAnchor.MiddleRight;
        resultStatsRight.lineSpacing = 1.24f;
        var rRt = resultStatsRight.rectTransform;
        rRt.anchorMin = new Vector2(0.55f, 0f); rRt.anchorMax = new Vector2(1f, 1f);
        rRt.offsetMin = new Vector2(0f, 18f); rRt.offsetMax = new Vector2(-36f, -18f);

        resultRecordText = MakeText(root.transform, "", 29, PaperInk, true);
        Place(resultRecordText.rectTransform, 0f, -402f, 880f, 56f);

        var retryBtn = MakePaperButton(root.transform, "Main lagi", 0f, -526f, 760f, 120f, AttackBtnFill, AttackBtnBorder, PaperCard, 46, StartStage);
        resultRetryLabel = retryBtn.GetComponentInChildren<Text>();

        MakePaperButton(root.transform, "Ke judul", 0f, -668f, 760f, 106f, MenuBtnFill, PaperBorder, PaperInk, 40, ShowTitle);
    }

    void BuildPaperStar(Transform parent, float x, float y, float size, float rot)
    {
        var sh = MakeImage(parent, starPaperSprite, PaperShadow);
        sh.raycastTarget = false;
        Place(sh.rectTransform, x + 5f, y - 7f, size, size);
        sh.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);

        var fg = MakeImage(parent, starPaperSprite, GoldPaper);
        fg.raycastTarget = false;
        Place(fg.rectTransform, x, y, size, size);
        fg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    void BuildPausePanel()
    {
        pausePanel = MakeImage(safeRoot, square, new Color(0.16f, 0.10f, 0.06f, 0.72f)).gameObject;
        pausePanel.name = "PausePanel";
        Stretch(pausePanel.GetComponent<RectTransform>());

        var card = MakePaperBox(pausePanel.transform, PaperCard, PaperBorder, 24f, 8f, -11f);
        Place(card.transform.parent.GetComponent<RectTransform>(), 0f, 0f, 760f, 650f);

        var title = MakeText(card.transform, "Jeda", 66, PaperInk, true);
        Place(title.rectTransform, 0f, 215f, 680f, 92f);

        MakePaperButton(card.transform, "Lanjut", 0f, 75f, 520f, 112f, AttackBtnFill, AttackBtnBorder, PaperCard, 44, () => TogglePause(false));
        MakePaperButton(card.transform, "Ulang Stage", 0f, -65f, 520f, 112f, ShuffleBtnFill, ShuffleBtnBorder, PaperCard, 42, StartStage);
        MakePaperButton(card.transform, "Ke Judul", 0f, -205f, 520f, 112f, DangerBtnFill, DangerBtnBorder, PaperCard, 42, ShowTitle);
    }

    // ------------------------------------------------------------------------
    // PAPER UI WIDGET BUILDERS
    // ------------------------------------------------------------------------

    struct RibbonParts { public RectTransform root; public Image body, tailL, tailR; }

    RibbonParts BuildPaperRibbon(Transform parent, float x, float y, float w, float h, Color bodyCol, Color tailCol)
    {
        var root = new GameObject("PaperRibbon", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        Place(root, x, y, w, h);

        float tailW = 84f;
        float tailH = h * 0.78f;

        // Left & right forked paper tails with drop shadow
        var tailLSh = MakeImage(root, ribbonTailLeftSprite, PaperShadow);
        tailLSh.raycastTarget = false;
        Place(tailLSh.rectTransform, -w * 0.5f - tailW * 0.25f + 5f, -12f, tailW, tailH);

        var tailL = MakeImage(root, ribbonTailLeftSprite, tailCol);
        tailL.raycastTarget = false;
        Place(tailL.rectTransform, -w * 0.5f - tailW * 0.25f, -5f, tailW, tailH);

        var tailRSh = MakeImage(root, ribbonTailRightSprite, PaperShadow);
        tailRSh.raycastTarget = false;
        Place(tailRSh.rectTransform, w * 0.5f + tailW * 0.25f + 5f, -12f, tailW, tailH);

        var tailR = MakeImage(root, ribbonTailRightSprite, tailCol);
        tailR.raycastTarget = false;
        Place(tailR.rectTransform, w * 0.5f + tailW * 0.25f, -5f, tailW, tailH);

        // Main cream cardstock band in front
        var body = MakePaperBox(root, bodyCol, PaperBorder, 10f, 6f, -9f);
        Stretch(body.transform.parent.GetComponent<RectTransform>());

        return new RibbonParts { root = root, body = body, tailL = tailL, tailR = tailR };
    }

    // Cardstock box with short warm-brown shadow (+shX, shY) and cut border + lit top-left lip
    Image MakePaperBox(Transform parent, Color fill, Color borderTint, float radius, float shX, float shY)
    {
        var wrap = new GameObject("PaperCard", typeof(RectTransform));
        wrap.transform.SetParent(parent, false);

        var shadow = MakeSlicedPaper(wrap.transform, paperCardFlatSprite, PaperShadow, radius);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(shX, shY);
        sRt.offsetMax = new Vector2(shX, shY);

        var face = MakeSlicedPaper(wrap.transform, paperCardSprite, fill, radius);
        face.name = "Face";
        Stretch(face.rectTransform);
        return face;
    }

    Button MakeInlinePaperButton(Transform parent, string label, float width, float height, Color fill, Color borderCol, Color textCol, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("PaperBtn_" + (string.IsNullOrEmpty(label) ? "Icon" : label), typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var le = go.AddComponent<LayoutElement>();
        if (width > 0f) le.preferredWidth = width;
        le.preferredHeight = height;

        return WirePaperButton(go, label, fill, textCol, fontSize, 18f, new Vector2(5f, -7f), onClick);
    }

    Button MakePaperButton(Transform parent, string label, float x, float y, float w, float h, Color fill, Color borderCol, Color textCol, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("PaperBtn_" + label, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Place(go.GetComponent<RectTransform>(), x, y, w, h);

        return WirePaperButton(go, label, fill, textCol, fontSize, 20f, new Vector2(6f, -9f), onClick);
    }

    Button WirePaperButton(GameObject go, string label, Color fill, Color textCol, int fontSize, float radius, Vector2 shadowOffset, UnityEngine.Events.UnityAction onClick)
    {
        var shadow = MakeSlicedPaper(go.transform, paperCardFlatSprite, PaperShadowStrong, radius);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = shadowOffset;
        sRt.offsetMax = shadowOffset;

        var face = MakeSlicedPaper(go.transform, paperCardSprite, fill, radius);
        face.name = "Face";
        Stretch(face.rectTransform);

        var b = go.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.targetGraphic = face;
        b.onClick.AddListener(() => onClick());

        var press = go.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = shadowOffset;
        press.pressedFaceShift = new Vector2(shadowOffset.x * 0.55f, shadowOffset.y * 0.55f);

        if (!string.IsNullOrEmpty(label))
        {
            var txt = MakeText(face.rectTransform, label, fontSize, textCol, true);
            Stretch(txt.rectTransform);
        }
        return b;
    }

    RawImage MakeTiledPaperBg(Transform parent, string name, Color tint)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
        go.transform.SetParent(parent, false);
        var raw = go.GetComponent<RawImage>();
        raw.texture = paperTileTex;
        raw.color = tint;
        raw.uvRect = new Rect(0f, 0f, 4.5f, 8f);
        raw.raycastTarget = false;
        Stretch(raw.rectTransform);
        return raw;
    }

    Image MakeSlicedPaper(Transform parent, Sprite sp, Color c, float radius)
    {
        var img = MakeImage(parent, sp, c);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 22f / Mathf.Max(4f, radius);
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

    // ------------------------------------------------------------------------
    // ONE-TIME PROCEDURAL PAPER SPRITES
    // ------------------------------------------------------------------------

    // Seamless 256x256 warm cardstock fibre tile (created once at Start)
    static Texture2D MakePaperTileTexture(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };
        var rng = new System.Random(1337);
        var buf = new Color[n * n];
        for (int i = 0; i < buf.Length; i++)
        {
            float g = 0.975f + (float)(rng.NextDouble() * 0.045 - 0.022);
            buf[i] = new Color(g, g * 0.992f, g * 0.978f, 1f);
        }
        // Soft subtle paper fibres (warm short strokes)
        for (int f = 0; f < 420; f++)
        {
            float x0 = (float)rng.NextDouble() * n;
            float y0 = (float)rng.NextDouble() * n;
            float ang = (float)(rng.NextDouble() * Mathf.PI);
            float len = 6f + (float)rng.NextDouble() * 14f;
            float delta = rng.NextDouble() > 0.5 ? -0.028f : 0.020f;
            int steps = Mathf.CeilToInt(len);
            for (int s = 0; s <= steps; s++)
            {
                int px = (Mathf.RoundToInt(x0 + Mathf.Cos(ang) * s) % n + n) % n;
                int py = (Mathf.RoundToInt(y0 + Mathf.Sin(ang) * s) % n + n) % n;
                int idx = py * n + px;
                var c = buf[idx];
                c.r = Mathf.Clamp01(c.r + delta);
                c.g = Mathf.Clamp01(c.g + delta * 0.95f);
                c.b = Mathf.Clamp01(c.b + delta * 0.85f);
                buf[idx] = c;
            }
        }
        tex.SetPixels(buf);
        tex.Apply();
        return tex;
    }

    // 9-slice cardstock sprite: thin warm-brown cut edge (#6a4524) + top-left lit lip + subtle paper tooth
    static Sprite MakePaperCardSprite(int n, int r, bool withBorderAndLip)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var rng = new System.Random(42);
        Color border = new Color(0.45f, 0.30f, 0.16f, 1f);
        for (int y = 0; y < n; y++)
        {
            float v = y / (float)(n - 1);
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1);
                var p = new Vector2(Mathf.Clamp(x + 0.5f, r, n - r), Mathf.Clamp(y + 0.5f, r, n - r));
                float distIn = r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), p);
                float alpha = Mathf.Clamp01(distIn + 0.5f);
                if (alpha <= 0.001f) { tex.SetPixel(x, y, Color.clear); continue; }

                if (!withBorderAndLip)
                {
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    continue;
                }

                // Subtle cardstock shade (lit from top-left) + micro paper grain
                float grain = (float)(rng.NextDouble() * 0.032 - 0.016);
                float lightBias = Mathf.Lerp(0.95f, 1.015f, (v * 0.65f + (1f - u) * 0.35f));
                float bodyV = Mathf.Clamp01(lightBias + grain);
                Color col = new Color(bodyV, bodyV, bodyV, alpha);

                if (distIn < 3.0f)
                {
                    // Warm cut edge
                    col = new Color(border.r, border.g, border.b, alpha);
                }
                else if (distIn < 6.2f && (y > n - 9 || x < 9))
                {
                    // Pale paper lip highlight on top-left cut edge only!
                    col = new Color(1f, 0.995f, 0.98f, alpha);
                }
                else if (distIn < 5.5f && (y < 8 || x > n - 8))
                {
                    // Gentle bottom-right thickness bevel
                    col = new Color(0.86f, 0.83f, 0.79f, alpha);
                }
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        int b = r + 6;
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
    }

    static Sprite MakeRibbonTailSprite(int w, int h, bool leftSide)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
        {
            float v = Mathf.Abs((y / (float)(h - 1)) - 0.5f) * 2f; // 0 at vertical middle, 1 at top/bottom
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1); // 0 left, 1 right
                float edge = leftSide ? (0.34f * (1f - v)) : (1f - 0.34f * (1f - v));
                bool inside = leftSide ? (u >= edge) : (u <= edge);
                bool border = y < 3 || y >= h - 3 || (leftSide ? (u >= edge && u < edge + 0.07f) : (u <= edge && u > edge - 0.07f));
                if (!inside) { tex.SetPixel(x, y, Color.clear); continue; }
                float shade = Mathf.Lerp(0.84f, 1.0f, leftSide ? (1f - u) : u);
                tex.SetPixel(x, y, border ? new Color(0.45f, 0.28f, 0.16f, 1f) : new Color(shade, shade, shade, 1f));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }

    // Two-layer cut-paper flame icon for Fire tiles (warm orange outer + cream-yellow inner, brown cut edge)
    static Sprite MakePaperFlameSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color outer = Hex(0xff9f38), inner = Hex(0xfff0a8), edge = PaperBorder;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x / (float)(n - 1)) * 2f - 1f;
                float v = (y / (float)(n - 1));
                float taper = Mathf.Pow(1f - Mathf.Clamp01(v), 0.7f);
                float bend = Mathf.Sin(v * Mathf.PI) * 0.14f;
                float wOut = 0.72f * taper * Mathf.Sqrt(Mathf.Clamp01(v * 3.4f));
                float dOut = Mathf.Abs(u - bend) - wOut;
                float wIn = 0.38f * Mathf.Pow(1f - Mathf.Clamp01(v * 1.25f), 0.75f) * Mathf.Sqrt(Mathf.Clamp01(v * 4.5f));
                float dIn = Mathf.Abs(u - bend * 0.6f) - wIn;
                if (v < 0.08f || v > 0.94f || dOut > 0.08f) tex.SetPixel(x, y, Color.clear);
                else if (dOut > 0f) tex.SetPixel(x, y, edge);
                else if (dIn < 0f && v > 0.14f && v < 0.68f) tex.SetPixel(x, y, inner);
                else tex.SetPixel(x, y, outer);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Cut-paper leaf + cross icon for Heal tiles
    static Sprite MakePaperLeafSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color fill = Hex(0xd8f2be), plus = Hex(0x3a6f2e), edge = PaperBorder;
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        float r = n * 0.40f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - c;
                float dist = d.magnitude;
                if (dist > r + 3.5f) { tex.SetPixel(x, y, Color.clear); continue; }
                if (dist > r) { tex.SetPixel(x, y, edge); continue; }
                bool onPlus = (Mathf.Abs(d.x) < n * 0.085f && Mathf.Abs(d.y) < n * 0.24f) ||
                              (Mathf.Abs(d.y) < n * 0.085f && Mathf.Abs(d.x) < n * 0.24f);
                tex.SetPixel(x, y, onPlus ? plus : fill);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Cut-paper brass padlock icon matching Genderuwo's padlock for Locked tiles!
    static Sprite MakePaperPadlockSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color brass = Hex(0xdca642), brassLit = Hex(0xf2cb72), shackle = Hex(0x9c7c48), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1);
                float v = y / (float)(n - 1);
                // U-shackle in top half (v 0.52..0.90)
                float dx = u - 0.5f, dy = v - 0.58f;
                float rSh = Mathf.Sqrt(dx * dx + dy * dy);
                bool inShackle = v >= 0.52f && rSh <= 0.26f && rSh >= 0.14f;
                bool shackleEdge = v >= 0.52f && ((rSh <= 0.295f && rSh > 0.26f) || (rSh < 0.14f && rSh >= 0.105f));

                // Brass rectangular body in bottom half (u 0.16..0.84, v 0.10..0.56)
                bool inBody = u >= 0.18f && u <= 0.82f && v >= 0.12f && v <= 0.55f;
                bool bodyEdge = !inBody && u >= 0.14f && u <= 0.86f && v >= 0.08f && v <= 0.59f;

                if (inBody)
                {
                    float khR = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.37f) * (v - 0.37f));
                    bool keyHole = khR < 0.065f || (v < 0.37f && v > 0.20f && Mathf.Abs(u - 0.5f) < Mathf.Lerp(0.055f, 0.028f, (v - 0.20f) / 0.17f));
                    bool band = (v > 0.45f && v < 0.51f) || (v > 0.15f && v < 0.21f);
                    tex.SetPixel(x, y, keyHole ? edge : band ? brassLit : brass);
                }
                else if (bodyEdge || shackleEdge) tex.SetPixel(x, y, edge);
                else if (inShackle) tex.SetPixel(x, y, shackle);
                else tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeCircleSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float r = n * 0.48f;
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c))));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakePaperStarSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float outerR = n * 0.45f, innerR = n * 0.22f;
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - c;
                float ang = Mathf.Atan2(d.y, d.x) - Mathf.PI * 0.5f;
                float sector = Mathf.PI * 2f / 5f;
                float local = Mathf.Abs(((ang + Mathf.PI * 4f) % sector) - sector * 0.5f);
                float maxR = Mathf.Lerp(innerR, outerR, local / (sector * 0.5f));
                float dist = maxR - d.magnitude;
                float a = Mathf.Clamp01(dist + 0.5f);
                if (a <= 0.01f) { tex.SetPixel(x, y, Color.clear); continue; }
                tex.SetPixel(x, y, dist < 3.0f ? new Color(0.45f, 0.28f, 0.16f, a) : new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakePaperMoonSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float r = n * 0.44f;
        Vector2 c1 = new Vector2(n * 0.48f, n * 0.5f);
        Vector2 c2 = new Vector2(n * 0.65f, n * 0.58f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float d1 = r - Vector2.Distance(p, c1);
                float d2 = (r * 0.85f) - Vector2.Distance(p, c2);
                float a = Mathf.Clamp01(Mathf.Clamp01(d1) - Mathf.Clamp01(d2));
                if (a <= 0.01f) { tex.SetPixel(x, y, Color.clear); continue; }
                bool edge = d1 < 3.0f || d2 > -3.0f;
                tex.SetPixel(x, y, edge ? new Color(0.55f, 0.42f, 0.30f, a) : new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeKerisPaperIcon(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color blade = Hex(0xdde5ed), hilt = Hex(0xe2ae45), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)n, v = y / (float)n;
                float diag = u - v, sum = u + v;
                float wave = Mathf.Sin(sum * 16f) * 0.035f;
                float bladeDist = Mathf.Abs(diag - wave);
                float bladeHalf = Mathf.Lerp(0.085f, 0.018f, Mathf.Clamp01((sum - 0.5f) / 1.2f));
                Color c = Color.clear;
                if (sum >= 0.48f && sum <= 1.72f)
                {
                    if (bladeDist < bladeHalf) c = blade;
                    else if (bladeDist < bladeHalf + 0.042f) c = edge;
                }
                float hx = Mathf.Abs(u - 0.24f) + Mathf.Abs(v - 0.24f);
                if (hx < 0.13f) c = hilt;
                else if (hx < 0.175f) c = edge;
                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeGongPaperIcon(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Vector2 c = new Vector2(n * 0.5f, n * 0.5f);
        float outer = n * 0.42f, boss = n * 0.15f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                if (d > outer + 3.2f) { tex.SetPixel(x, y, Color.clear); continue; }
                if (d > outer || Mathf.Abs(d - boss) < 2.2f) { tex.SetPixel(x, y, PaperInk); continue; }
                tex.SetPixel(x, y, d < boss ? Hex(0xf2cb72) : Hex(0xdca642));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite MakeDashedPaperSlot(int w, int h, int r)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = new Vector2(Mathf.Clamp(x + 0.5f, r, w - r), Mathf.Clamp(y + 0.5f, r, h - r));
                float dist = r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), p);
                bool onBorder = dist >= 0f && dist <= 3.5f;
                bool dash = ((x + y) / 14) % 2 == 0;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, onBorder && dash ? 0.65f : 0f));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }
}
