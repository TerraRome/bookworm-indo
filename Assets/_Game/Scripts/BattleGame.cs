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
public partial class BattleGame : MonoBehaviour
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
    static readonly Color PaperTileFog = Hex(0xdad4c8);
    static readonly Color PaperBorder = Hex(0x6a4524);
    static readonly Color TintBadak = Hex(0x9aa58f);
    static readonly Color TintBanteng = Hex(0xc98a6a);
    static readonly Color TintBadakElite = Hex(0x6f7a68);
    static readonly Color EliteAuraPurple = new Color(0.56f, 0.30f, 0.78f, 0.36f);
    static readonly Color TopengCharcoal = Hex(0x2b2630);
    static readonly Color SambalBadgeBg = Hex(0xd84e2a);
    static readonly Color BerkahTagBg = Hex(0x5d8d5e);
    static readonly Color ItemTagBg = Hex(0xc98332);
    static readonly Color BuffChipBg = Hex(0xe4d7bf);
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
    static readonly Color RarePurple = Hex(0x8a5cc7);
    static readonly Color RarePurpleLight = Hex(0xc9a8f2);
    static readonly Color[] ConfettiPalette =
    {
        Hex(0xe5b449), Hex(0xc44c34), Hex(0x7fb05a),
        Hex(0x63a6c8), Hex(0xf4ecdc), Hex(0xe56b38)
    };

    static readonly string[] EnemyAttackNames = { "Cakar", "Pukul", "Hantam" };
    static readonly float[] ParallaxLayerPx = { 0f, 2f, 4f, 6f, 10f };

    [Header("Paper Character Prefabs (wired by PaperAssetBuilder)")]
    [SerializeField] GameObject heroPaperPrefab;
    [SerializeField] GameObject tuyulPaperPrefab;
    [SerializeField] GameObject genderuwoPaperPrefab;
    [SerializeField] GameObject butoPaperPrefab;

    [Header("Battle Arena 5 Paper Layers (bg_1_langit .. bg_5_depan)")]
    [SerializeField] Sprite[] arenaLayerSprites = new Sprite[5];

    [Header("Java Map 3 Paper Tiles (peta_jawa_dasar_1..3)")]
    [SerializeField] Sprite[] mapTileSprites = new Sprite[3];

    HashSet<string> dictionary;
    SaveData save;
    ProvinsiData banten;
    BantenRun run;
    Battle battle;
    readonly System.Random rewardRng = new System.Random();
    bool isDebugMode;
    readonly List<int> picks = new List<int>();
    bool busy;
    int screenState; // 0 = Title, 1 = Battle, 2 = Result, 3 = Map
    MapScreen mapScreen;

    Font fontBold, fontRegular;
    Texture2D paperTileTex;
    Sprite square, circle, paperCardSprite, paperCardFlatSprite, paperBarSprite;
    Sprite ribbonTailLeftSprite, ribbonTailRightSprite;
    Sprite fireFlameSprite, healLeafSprite, padlockIconSprite, kerisIconSprite, lontarIconSprite, gasingIconSprite, golokIconSprite, dashedSlotSprite;
    Sprite crackOverlaySprite, topengSenyapSprite;
    Sprite paperSwordSprite, paperScrapSprite;
    readonly Sprite[] topengShardSprites = new Sprite[3];
    Sprite starPaperSprite, moonPaperSprite;

    RectTransform safeRoot, arenaRect, arenaCharsLayer, arenaFxLayer;
    RectTransform heroAnchor, enemyAnchor, reactionBubble, bannerRect, wordRowRect;
    readonly RectTransform[] battleBgLayers = new RectTransform[5];
    readonly RectTransform[] titleBgLayers = new RectTransform[5];
    readonly Image[] resultBgLayers = new Image[5];
    readonly RectTransform[] resultBgLayerRts = new RectTransform[5];

    GameObject titlePanel, battlePanel, resultPanel, pausePanel, pusakaPickPanel, rewardPickPanel;
    GameObject winVisuals, loseVisuals, loseTipsBox, resultGolokBadgeGo;
    RawImage fullPaperBg, resultPaperBg;
    Image playerBarFill, enemyBarFill, flashOverlay, intentPanelBg;
    Image resultRibbonBody, resultRibbonTailL, resultRibbonTailR;
    Text playerHpLabel, stageLabel, enemyHpLabel, intentNameText, intentAtkText, intentTelegraphText;
    GameObject buffChipsBar, sambalBadgeGo;
    Text buffChipsText;
    Text wordDisplayText, formulaText, damagePreviewText, logText, reactionText, bannerText;
    Text titleRecordText, resultTitleText, resultSubText, resultStatsLeft, resultStatsRight, resultRecordText, resultRetryLabel, resultSecondaryLabel, loseTipText;
    Button resultRetryButton, resultSecondaryButton;
    Button undoButton, attackButton, shuffleButton;
    Text shuffleLabel, shuffleSubLabel, shuffleFreeBadgeText;
    GameObject shuffleFreeBadgeGo;
    CanvasGroup attackGroup;

    // Live Sabuk Item Row (3 slots, Banten run)
    GameObject sabukRowGo;
    readonly RectTransform[] sabukSlotRects = new RectTransform[SaveData.MaxSabuk];
    readonly GameObject[] sabukSlotFilledGo = new GameObject[SaveData.MaxSabuk];
    readonly GameObject[] sabukSlotEmptyGo = new GameObject[SaveData.MaxSabuk];
    readonly Image[] sabukSlotIconBgs = new Image[SaveData.MaxSabuk];
    readonly Text[] sabukSlotIconLetters = new Text[SaveData.MaxSabuk];
    readonly Text[] sabukSlotNames = new Text[SaveData.MaxSabuk];
    readonly Button[] sabukSlotButtons = new Button[SaveData.MaxSabuk];

    // Reward Picker Overlay (Banten stage 1-5)
    Text rewardPickSubtitle, rewardPickFooter;
    GameObject rewardCardsContainer, rewardBeltFullSubPanel;
    readonly GameObject[] rewardCardRoots = new GameObject[3];
    readonly Image[] rewardCardIconBgs = new Image[3];
    readonly Text[] rewardCardIconLetters = new Text[3];
    readonly Text[] rewardCardTitles = new Text[3];
    readonly Text[] rewardCardDescs = new Text[3];
    readonly Image[] rewardCardTagBgs = new Image[3];
    readonly Text[] rewardCardTagTexts = new Text[3];
    readonly Button[] rewardBeltDiscardBtns = new Button[SaveData.MaxSabuk];
    readonly Text[] rewardBeltDiscardLabels = new Text[SaveData.MaxSabuk];
    readonly List<Reward> currentRewardChoices = new List<Reward>(3);
    Reward pendingReplaceReward;
    System.Action onRewardCompleteCallback;

    // Live Pusaka Row (3 slots) & Paper Tooltip
    readonly RectTransform[] pusakaSlotRects = new RectTransform[Battle.MaxPusaka];
    readonly GameObject[] pusakaSlotFilledGo = new GameObject[Battle.MaxPusaka];
    readonly GameObject[] pusakaSlotEmptyGo = new GameObject[Battle.MaxPusaka];
    readonly Image[] pusakaSlotIcons = new Image[Battle.MaxPusaka];
    readonly Text[] pusakaSlotNames = new Text[Battle.MaxPusaka];
    GameObject pusakaTooltipGo;
    RectTransform pusakaTooltipRect;
    Text pusakaTooltipTitle, pusakaTooltipDesc;
    int openPusakaTooltipSlot = -1;
    float pusakaTooltipTimer;

    // Pusaka Picker Overlay (reusable for Battle & TASK-006 Map)
    Text pusakaPickSubtitle, pusakaPickFooter;
    readonly GameObject[] pusakaCardRoots = new GameObject[Battle.MaxPusaka];
    readonly Image[] pusakaCardIcons = new Image[Battle.MaxPusaka];
    readonly Text[] pusakaCardTitles = new Text[Battle.MaxPusaka];
    readonly Text[] pusakaCardDescs = new Text[Battle.MaxPusaka];
    readonly PusakaId[] pusakaCardIds = new PusakaId[Battle.MaxPusaka];
    System.Action<PusakaId> onPusakaPickedCallback;

    // Live PaperPuppets (Title, Battle, Result)
    PaperPuppet titleHeroPuppet, titleTuyulPuppet;
    PaperPuppet heroPuppet;
    PaperPuppet activeEnemyPuppet;
    int activeEnemyPuppetIdx;
    readonly PaperPuppet[] enemyPuppets = new PaperPuppet[3];
    readonly Image[] enemyMaskImages = new Image[3];
    readonly Vector2[] enemyMaskHomePos = new Vector2[3];
    Image enemyEliteAura;
    Color activeEnemyTint = Color.white;
    float maskWobbleT = -1f;
    float maskBaseTilt;
    PaperPuppet resultHeroPuppet;

    // Pre-allocated Attack Tier & Topeng FX (zero-alloc in Update)
    enum FxMode : byte { None, Fall, Tornado }
    struct FxParticle
    {
        public Image img;
        public RectTransform rt;
        public FxMode mode;
        public float life, maxLife;
        public Vector2 pos, vel, center;
        public float spin, gravity, angle, angVel, radiusStart, radiusEnd, heightRise;
        public Color baseColor;
    }
    const int FxPoolSize = 36;
    readonly FxParticle[] fxPool = new FxParticle[FxPoolSize];
    Image swordSlashImg;
    RectTransform swordSlashRt;
    RectTransform attackBannerRoot;
    Image attackBannerFace;
    Text attackBannerText;
    RectTransform rapalBannerRoot;
    Image rapalBannerFace;
    Text rapalBannerText;
    int hitStopId;
    float shakeTrauma, shakeTime;

    // 4x4 Paper Letter Tiles
    readonly Button[] tiles = new Button[Battle.Size];
    readonly Image[] tileFaces = new Image[Battle.Size];
    readonly Image[] tileShadows = new Image[Battle.Size];
    readonly Image[] tileSpecialIcons = new Image[Battle.Size];
    readonly Image[] tileCrackOverlays = new Image[Battle.Size];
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
        save = SaveStore.Load();
        banten = SaveStore.LoadProvinsi("banten");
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

        if (mapTileSprites == null || mapTileSprites.Length < 3)
            mapTileSprites = new Sprite[3];
        for (int i = 0; i < 3; i++)
        {
            if (mapTileSprites[i] == null)
                mapTileSprites[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/_Game/Art/Paper/Peta/peta_jawa_dasar_{i + 1}.png");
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
        Debug.Assert(
            Mathf.Approximately(Battle.LengthBonus(3), 1f) &&
            Mathf.Approximately(Battle.LengthBonus(4), 1.25f) &&
            Mathf.Approximately(Battle.LengthBonus(5), 2f) &&
            Mathf.Approximately(Battle.LengthBonus(6), 2.5f) &&
            Mathf.Approximately(Battle.LengthBonus(7), 3f) &&
            Mathf.Approximately(Battle.LengthBonus(8), 3.5f),
            "Bonus panjang kata salah");
        Debug.Assert(Battle.LetterValue('a') == 1 && Battle.LetterValue('q') == 5, "Nilai huruf salah");
        Debug.Assert(Battle.IntermissionHeal == 25, "IntermissionHeal salah");

        // Cek angka musuh baru & pola giliran Tuyul (45 HP, atk 4, Nyolong Dikit tiap 2 giliran)
        var b = new Battle(dictionary, 1);
        Debug.Assert(b.Enemies[0].MaxHp == 45 && b.Enemies[0].Attack == 4 && b.Enemies[0].AbilityEvery == 2, "Angka Tuyul salah");
        Debug.Assert(b.Enemies[1].MaxHp == 80 && b.Enemies[1].Attack == 6 && b.Enemies[1].AbilityEvery == 3, "Angka Genderuwo salah");
        Debug.Assert(b.Enemies[2].MaxHp == 130 && b.Enemies[2].Attack == 7 && b.Enemies[2].AbilityEvery == 4, "Angka Buto salah");
        int hp = b.Enemies[0].Hp;
        Debug.Assert(Battle.TurnsUntilAbility(b.Current) == 1, "Hitungan giliran jurus awal Tuyul salah");
        for (int i = 0; i < 4; i++) b.Shuffle();
        Debug.Assert(b.PlayerHp == b.PlayerMaxHp - 2 * b.Enemies[0].Attack && b.Enemies[0].Hp == hp, "Giliran musuh salah: HP " + b.PlayerHp);
        Debug.Assert(b.Turns == 4 && b.WordsPlayed == 0, "Statistik giliran salah");

        // Cek Submit + sembuh antar pertarungan (+25 HP)
        var b2 = new Battle(dictionary, 2);
        b2.Board[0].Letter = 'm'; b2.Board[1].Letter = 'a'; b2.Board[2].Letter = 'k'; b2.Board[3].Letter = 'a'; b2.Board[4].Letter = 'n';
        b2.PlayerHp = 70;
        b2.Current.Hp = 5;
        bool ok = b2.Submit(new List<int> { 0, 1, 2, 3, 4 });
        Debug.Assert(ok && b2.WordsPlayed == 1 && b2.LongestWord == "MAKAN" && b2.BestHit > 0 && b2.TotalDamage == b2.BestHit, "Statistik Submit salah");
        Debug.Assert(b2.EnemyIndex == 1 && b2.PlayerHp == 70 + Battle.IntermissionHeal, "Sembuh antar pertarungan salah");

        // Cek Lontar Anti-Lowbat: dari HP 60 -> PlayerMaxHp==120 dan HP==80
        var bl = new Battle(dictionary, 3);
        bl.PlayerHp = 60;
        bl.AddPusaka(PusakaId.LontarAntiLowbat);
        Debug.Assert(bl.PlayerMaxHp == 120 && bl.PlayerHp == 80, "Pusaka Lontar Anti-Lowbat salah");

        // Cek Keris Aksara: kata 5 huruf = round(x*1.25), kata 4 huruf tidak berubah
        var bk = new Battle(dictionary, 4);
        char[] wordChars = { 'm', 'a', 'k', 'a', 'n' };
        for (int i = 0; i < 5; i++)
        {
            bk.Board[i].Letter = wordChars[i];
            bk.Board[i].Kind = TileKind.Normal;
            bk.Board[i].Locked = false;
            bk.Board[i].Empty = false;
        }
        var pick5 = new List<int> { 0, 1, 2, 3, 4 };
        var pick4 = new List<int> { 0, 1, 2, 3 };
        int dmg5Before = bk.Damage(pick5);
        int dmg4Before = bk.Damage(pick4);
        bk.AddPusaka(PusakaId.KerisAksara);
        int dmg5After = bk.Damage(pick5);
        int dmg4After = bk.Damage(pick4);
        Debug.Assert(dmg5After == (int)System.Math.Round(dmg5Before * 1.25f), "Pusaka Keris Aksara (5 huruf) salah");
        Debug.Assert(dmg4After == dmg4Before, "Pusaka Keris Aksara tidak boleh ubah kata 4 huruf");

        // Cek Gasing Turbo: 2x Shuffle tidak ubah HP & tidak majukan musuh; ke-3 memajukan
        var bg = new Battle(dictionary, 5);
        bg.AddPusaka(PusakaId.GasingTurbo);
        int bgHp0 = bg.PlayerHp;
        int bgEnemyTurn0 = bg.Current.Turn;
        EnemyAction bgEnemyNext0 = bg.Current.Next;
        bg.Shuffle();
        Debug.Assert(bg.PlayerHp == bgHp0 && bg.Current.Turn == bgEnemyTurn0 && bg.Current.Next == bgEnemyNext0 && bg.FreeShufflesLeft == 1 && !bg.LastEnemyActed, "Gasing Turbo kocok #1 salah");
        bg.Shuffle();
        Debug.Assert(bg.PlayerHp == bgHp0 && bg.Current.Turn == bgEnemyTurn0 && bg.Current.Next == bgEnemyNext0 && bg.FreeShufflesLeft == 0 && !bg.LastEnemyActed, "Gasing Turbo kocok #2 salah");
        bg.Shuffle();
        Debug.Assert(bg.PlayerHp == bgHp0 - bg.Current.Attack && bg.Current.Turn == bgEnemyTurn0 + 1 && bg.LastEnemyActed, "Gasing Turbo kocok #3 harus memajukan musuh");

        // Cek tidak ada pusaka ganda dan maksimal 3
        var bp = new Battle(dictionary, 6);
        bool addKeris1 = bp.AddPusaka(PusakaId.KerisAksara);
        bool addKeris2 = bp.AddPusaka(PusakaId.KerisAksara);
        Debug.Assert(addKeris1 && !addKeris2 && bp.Pusaka.Count == 1, "Pusaka ganda lolos");
        bool addLontar = bp.AddPusaka(PusakaId.LontarAntiLowbat);
        bool addGasing = bp.AddPusaka(PusakaId.GasingTurbo);
        Debug.Assert(addLontar && addGasing && bp.Pusaka.Count == 3, "Tambah 3 pusaka gagal");
        bool addExtra = bp.AddPusaka(PusakaId.KerisAksara);
        Debug.Assert(!addExtra && bp.Pusaka.Count == Battle.MaxPusaka, "Batas maksimal 3 pusaka salah");

        // Cek data peta Jawa asli (TASK-006)
        var mapData = MapScreen.LoadMapDataFromResources();
        Debug.Assert(mapData != null && mapData.canvas != null && mapData.canvas.Length == 2 && Mathf.Approximately(mapData.canvas[0], 4320f) && Mathf.Approximately(mapData.canvas[1], 1920f), "Data peta Jawa salah");
        Debug.Assert(mapData.nodes != null && mapData.nodes.Length == 11, "Jumlah node peta Jawa harus 11");
        int pilotNodes = 0;
        foreach (var n in mapData.nodes) if (n.pilot_stage > 0) pilotNodes++;
        Debug.Assert(pilotNodes == 3, "Node pilot peta Jawa harus 3");

        // === TASK-008a: Banten, kotak bumbu 12 efek, berkah, item, sabuk, simpan ===
        var banten = SaveStore.LoadProvinsi("banten");
        Debug.Assert(banten != null && banten.id == "banten" && banten.pusaka == "GolokCiomas", "Data Banten gagal dimuat");
        var bantenEnemies = RunLogic.BuildEnemies(banten);
        Debug.Assert(bantenEnemies.Count == 6, "Banten harus punya 6 stage");
        Debug.Assert(bantenEnemies[0].Id == "badak" && bantenEnemies[0].MaxHp == 50 && bantenEnemies[0].Attack == 7 && bantenEnemies[0].Shield == Battle.PerisaiAmount, "Stage 1 Badak salah");
        Debug.Assert(bantenEnemies[1].Id == "banteng" && bantenEnemies[1].MaxHp == 45 && bantenEnemies[1].Attack == 8 && bantenEnemies[1].HasBuff(Effect.PanggilTeman), "Stage 2 Banteng salah");
        Debug.Assert(bantenEnemies[4].Id == "badak_elite" && bantenEnemies[4].MaxHp == 75 && bantenEnemies[4].Elite && bantenEnemies[4].HasBuff(Effect.Amuk), "Stage 5 Badak Elite salah");
        Debug.Assert(bantenEnemies[5].Id == "kapuk_kumbang" && bantenEnemies[5].MaxHp == 110 && bantenEnemies[5].Penjaga && bantenEnemies[5].Debuffs.Length == 2, "Stage 6 Penjaga Banten salah");

        // Helper set kata "makan" pada 5 ubin pertama
        void SetMakan(Battle bt)
        {
            char[] w = { 'm', 'a', 'k', 'a', 'n' };
            for (int i = 0; i < 5; i++)
            {
                bt.Board[i].Letter = w[i];
                bt.Board[i].Kind = TileKind.Normal;
                bt.Board[i].Locked = false;
                bt.Board[i].Empty = false;
                bt.Board[i].Cracked = false;
                bt.Board[i].Fog = 0;
            }
        }

        // 1) Retak (x0.6) & Golok Ciomas (kebal retak + x1.10 kata 5+) & Perisai (serap 12 dulu)
        {
            var eBadak = Battle.NewEnemy("badak", "Badak", 50, 7, new[] { Effect.Retak }, new[] { "Seruduk Cula" }, 1, new[] { Effect.Perisai }, new[] { "Kulit Baja" });
            var bt = new Battle(dictionary, 10, new List<Enemy> { eBadak });
            SetMakan(bt);
            int baseDmg = bt.Damage(pick5); // makan: 1+1+1+1+1=5 * 2.0 = 10
            bt.Board[0].Cracked = true;
            var crackedInfo = bt.DamagePreview(pick5);
            Debug.Assert(crackedInfo.Cracked && crackedInfo.Final == (int)System.Math.Round(baseDmg * Battle.RetakMultiplier), "Efek Retak x0,6 salah");
            Debug.Assert(crackedInfo.ShieldAbsorb == crackedInfo.Final, "Preview Perisai salah");

            bt.AddPusaka(PusakaId.GolokCiomas);
            var golokInfo = bt.DamagePreview(pick5);
            Debug.Assert(golokInfo.CrackIgnored && !golokInfo.Cracked && golokInfo.Final == (int)System.Math.Round(baseDmg * Battle.GolokDamageMultiplier), "Golok Ciomas harus kebal retak + x1,10 kata 5+");

            int hpBefore = bt.Current.Hp;
            bt.Submit(pick5); // dmg 11 diserap penuh oleh perisai 12 -> sisa perisai 1, HP tetap 50
            Debug.Assert(bt.Current.Shield == Battle.PerisaiAmount - golokInfo.Final && bt.Current.Hp == hpBefore, "Perisai harus menyerap damage dulu");
        }

        // 2) Bisu (hapus 1 vokal), Kabut (3 ubin tak bisa dipilih lalu hilang setelah 2 giliran musuh), dan rotasi Bisu|Kabut
        {
            var eKapuk = Battle.NewEnemy("kapuk", "Kapuk", 110, 9, new[] { Effect.Bisu, Effect.Kabut }, new[] { "Auman Senyap", "Bayang Hitam" }, 1, null, null);
            var bt = new Battle(dictionary, 11, new List<Enemy> { eKapuk });
            Debug.Assert(bt.Current.Next == EnemyAction.Debuff && bt.Current.NextEffect == Effect.Bisu, "Rotasi awal harus Bisu");
            bt.Shuffle(); // giliran 1 musuh -> Bisu
            int emptyAfterBisu = 0;
            for (int i = 0; i < Battle.Size; i++) if (bt.Board[i].Empty) emptyAfterBisu++;
            Debug.Assert(emptyAfterBisu == 1 && bt.LastEnemyEffect == Effect.Bisu, "Bisu harus menghapus 1 vokal");
            Debug.Assert(bt.Current.NextEffect == Effect.Kabut, "Rotasi berikutnya harus Kabut");

            bt.Shuffle(); // giliran 2 musuh -> Kabut (3 ubin Fog=2)
            int fogged = 0;
            for (int i = 0; i < Battle.Size; i++) if (bt.Board[i].Fog == Battle.KabutTurns && !bt.CanPick(i)) fogged++;
            Debug.Assert(fogged == Battle.KabutTiles && bt.LastEnemyEffect == Effect.Kabut, "Kabut harus menutup 3 ubin");

            // Ganti musuh ke attack biasa agar tidak menambah kabut baru, cek kabut hilang setelah 2 giliran musuh
            bt.Current.AbilityEvery = 99;
            bt.Current.Next = EnemyAction.Attack;
            bt.Board[0].Fog = 2;
            bt.Board[1].Fog = 2;
            bt.Board[2].Fog = 2;
            for (int i = 3; i < Battle.Size; i++) bt.Board[i].Fog = 0;
            bt.Board[3].Letter = 'm'; bt.Board[4].Letter = 'a'; bt.Board[5].Letter = 'k'; bt.Board[6].Letter = 'a'; bt.Board[7].Letter = 'n';
            bt.Submit(new List<int> { 3, 4, 5, 6, 7 }); // giliran musuh #1 -> Fog 2 -> 1
            Debug.Assert(bt.Board[0].Fog == 1 && !bt.CanPick(0), "Kabut giliran 1 harus masih aktif (Fog=1)");
            bt.Board[3].Letter = 'm'; bt.Board[4].Letter = 'a'; bt.Board[5].Letter = 'k'; bt.Board[6].Letter = 'a'; bt.Board[7].Letter = 'n';
            bt.Submit(new List<int> { 3, 4, 5, 6, 7 }); // giliran musuh #2 -> Fog 1 -> 0
            Debug.Assert(bt.Board[0].Fog == 0 && bt.CanPick(0), "Kabut harus hilang setelah 2 giliran musuh");
        }

        // 3) CuriHuruf, KunciUbin (2 ubin), AcakPaksa
        {
            var eCuri = Battle.NewEnemy("t", "TuyulTes", 50, 4, new[] { Effect.CuriHuruf }, new[] { "Curi" }, 1, null, null);
            var bt = new Battle(dictionary, 12, new List<Enemy> { eCuri });
            bt.Shuffle();
            int emptyCount = 0;
            for (int i = 0; i < Battle.Size; i++) if (bt.Board[i].Empty) emptyCount++;
            Debug.Assert(emptyCount == 1 && bt.LastEnemyEffect == Effect.CuriHuruf, "CuriHuruf harus mengosongkan 1 ubin");

            var eKunci = Battle.NewEnemy("g", "KunciTes", 50, 4, new[] { Effect.KunciUbin }, new[] { "Kunci" }, 1, null, null);
            var bt2 = new Battle(dictionary, 13, new List<Enemy> { eKunci });
            bt2.Shuffle();
            int lockedCount = 0;
            for (int i = 0; i < Battle.Size; i++) if (bt2.Board[i].Locked) lockedCount++;
            Debug.Assert(lockedCount == Battle.KunciTiles && bt2.LastEnemyEffect == Effect.KunciUbin, "KunciUbin harus mengunci 2 ubin");

            var eAcak = Battle.NewEnemy("a", "AcakTes", 50, 4, new[] { Effect.AcakPaksa }, new[] { "Acak" }, 1, null, null);
            var bt3 = new Battle(dictionary, 14, new List<Enemy> { eAcak });
            bt3.Board[0].Locked = true;
            char lockedChar = bt3.Board[0].Letter;
            bt3.Board[1].Cracked = true;
            bt3.Board[1].Letter = 'a'; // vokal: EnsureVowels tidak akan mengubahnya
            char crackedChar = bt3.Board[1].Letter;
            bt3.Board[2].Fog = 2;
            char foggedChar = bt3.Board[2].Letter;
            bt3.Shuffle(); // kocok pemain + AcakPaksa musuh: kunci, retak, kabut tetap
            Debug.Assert(bt3.LastEnemyEffect == Effect.AcakPaksa && bt3.Board[0].Locked && bt3.Board[0].Letter == lockedChar, "AcakPaksa salah");
            Debug.Assert(bt3.Board[1].Cracked && bt3.Board[1].Letter == crackedChar && bt3.Board[2].Fog == 1 && bt3.Board[2].Letter == foggedChar, "Kocok/AcakPaksa harus mempertahankan ubin retak dan kabut");
        }

        // 4) Racun (3 dmg x 3 giliran) & Regenerasi (+3 HP)
        {
            var eRacun = Battle.NewEnemy("r", "RacunTes", 50, 0, new[] { Effect.Racun }, new[] { "Bisa" }, 10, new[] { Effect.Regenerasi }, new[] { "Pulih" });
            var bt = new Battle(dictionary, 15, new List<Enemy> { eRacun });
            bt.Current.Hp = 30;
            bt.Current.Next = EnemyAction.Debuff;
            int hp0 = bt.PlayerHp;
            bt.Shuffle(); // terapkan Racun -> langsung kena tick #1 (-3), sisa 2; musuh +3 HP (33)
            Debug.Assert(bt.PlayerHp == hp0 - Battle.RacunDamage && bt.PoisonTurns == 2 && bt.Current.Hp == 33, "Racun/Regen giliran 1 salah");
            bt.Shuffle(); // tick #2 (-3), sisa 1; musuh 36
            bt.Shuffle(); // tick #3 (-3), sisa 0; musuh 39
            Debug.Assert(bt.PlayerHp == hp0 - 3 * Battle.RacunDamage && bt.PoisonTurns == 0 && bt.Current.Hp == 39, "Racun 3x3 / Regenerasi salah");
            bt.Shuffle(); // sudah tidak kena racun lagi
            Debug.Assert(bt.PlayerHp == hp0 - 3 * Battle.RacunDamage, "Racun tidak boleh berlanjut setelah 3 giliran");
        }

        // 5) Amuk (x1.5 saat HP < 50%), KebalKataPendek (=0 untuk <=4 huruf), PanggilTeman (2 dmg x 3 giliran), KumpulTenaga -> Smash
        {
            var eAmuk = Battle.NewEnemy("am", "AmukTes", 50, 8, new[] { Effect.Retak }, new[] { "Retak" }, 10, new[] { Effect.Amuk, Effect.KebalKataPendek }, new[] { "Amuk", "Kebal" });
            var bt = new Battle(dictionary, 16, new List<Enemy> { eAmuk });
            SetMakan(bt);
            var shortInfo = bt.DamagePreview(pick4);
            Debug.Assert(shortInfo.ShortImmune && shortInfo.Final == 0, "KebalKataPendek harus bikin damage kata 4 huruf = 0");
            bt.Current.Hp = 24; // < 25 (50%)
            int hpBefore = bt.PlayerHp;
            bt.Shuffle(); // Attack kena Amuk: 8 * 1.5 = 12
            Debug.Assert(bt.PlayerHp == hpBefore - 12, "Amuk x1,5 saat HP < 50% salah");

            var ePanggil = Battle.NewEnemy("pt", "BantengTes", 45, 0, new[] { Effect.KunciUbin }, new[] { "Hentakan" }, 10, new[] { Effect.PanggilTeman }, new[] { "Kawanan" });
            var btPt = new Battle(dictionary, 17, new List<Enemy> { ePanggil });
            btPt.Current.Next = EnemyAction.Debuff;
            int hpPt0 = btPt.PlayerHp;
            btPt.Shuffle(); // debuff + summon tick 1 (-2)
            btPt.Shuffle(); // tick 2 (-2)
            btPt.Shuffle(); // tick 3 (-2)
            btPt.Shuffle(); // habis
            Debug.Assert(btPt.PlayerHp == hpPt0 - 3 * Battle.PanggilTemanDamage && btPt.Current.SummonTurns == 0, "PanggilTeman 2 dmg x 3 giliran salah");

            var eButo = Battle.NewEnemy("bu", "ButoTes", 130, 7, new[] { Effect.KumpulTenaga }, new[] { "Full Smash" }, 10, null, null);
            var btBu = new Battle(dictionary, 18, new List<Enemy> { eButo });
            btBu.Current.Next = EnemyAction.Debuff;
            btBu.Shuffle(); // KumpulTenaga -> Next jadi Smash
            Debug.Assert(btBu.Current.Next == EnemyAction.Smash, "KumpulTenaga harus lanjut ke Smash");
            int hpBu0 = btBu.PlayerHp;
            btBu.Shuffle(); // Smash = 7 * 3 = 21
            Debug.Assert(btBu.PlayerHp == hpBu0 - 7 * Battle.SmashMultiplier, "Smash damage salah");
        }

        // 6) Berkah: NapasPanjang, TamengDaun, LidahTajam, MataElang
        {
            var eKabut = Battle.NewEnemy("kb", "KabutTes", 50, 8, new[] { Effect.Kabut }, new[] { "Bayang" }, 10, null, null);
            var bt = new Battle(dictionary, 19, new List<Enemy> { eKabut });
            bt.PlayerHp = 60;
            bt.AddBerkah(Berkah.NapasPanjang, new System.Random(1));
            Debug.Assert(bt.PlayerMaxHp == 115 && bt.PlayerHp == 75, "Berkah NapasPanjang salah");

            bt.AddBerkah(Berkah.TamengDaun, new System.Random(2));
            int hpTameng = bt.PlayerHp;
            bt.Current.Next = EnemyAction.Attack;
            bt.Shuffle(); // serangan pertama ditahan TamengDaun
            Debug.Assert(bt.PlayerHp == hpTameng && bt.LastTamengBlocked, "TamengDaun harus menahan serangan pertama");
            bt.Shuffle(); // serangan kedua masuk
            Debug.Assert(bt.PlayerHp == hpTameng - 8 && !bt.LastTamengBlocked, "TamengDaun hanya untuk serangan pertama");

            SetMakan(bt);
            int d4Before = bt.Damage(pick4);
            bt.AddBerkah(Berkah.LidahTajam, new System.Random(3));
            int d4After = bt.Damage(pick4);
            Debug.Assert(d4After == (int)System.Math.Round(d4Before * Battle.LidahTajamMultiplier), "Berkah LidahTajam salah");

            bt.AddBerkah(Berkah.MataElang, new System.Random(4));
            bt.Current.Next = EnemyAction.Debuff;
            bt.Shuffle(); // Kabut harus diblokir MataElang
            int anyFog = 0;
            for (int i = 0; i < Battle.Size; i++) if (bt.Board[i].Fog > 0) anyFog++;
            Debug.Assert(anyFog == 0, "MataElang harus kebal Kabut");

            // TamengDaun juga menahan Full Smash Buto
            var btSmash = new Battle(dictionary, 21);
            btSmash.EnemyIndex = 2;
            btSmash.Current.Next = EnemyAction.Smash;
            btSmash.AddBerkah(Berkah.TamengDaun, new System.Random(5));
            int hpBeforeSmash = btSmash.PlayerHp;
            btSmash.Shuffle();
            Debug.Assert(btSmash.PlayerHp == hpBeforeSmash && btSmash.LastTamengBlocked, "TamengDaun harus menahan Full Smash");

            // ApiPembuka langsung aktif di pertarungan tepat sesudah dipilih setelah Submit membebaskan musuh
            var runApi = new BantenRun(banten, new SaveData(), dictionary, 22);
            SetMakan(runApi.Battle);
            runApi.Battle.Current.Shield = 0;
            runApi.Battle.Current.Hp = 5;
            bool beatStage1 = runApi.Battle.Submit(pick5);
            Debug.Assert(beatStage1 && runApi.Battle.EnemyIndex == 1, "Stage 1 Banten harus bebas");
            int fireBefore = 0;
            for (int i = 0; i < Battle.Size; i++) if (runApi.Battle.Board[i].Kind == TileKind.Fire) fireBefore++;
            runApi.Battle.AddBerkah(Berkah.ApiPembuka, new System.Random(6));
            int fireAfter = 0;
            for (int i = 0; i < Battle.Size; i++) if (runApi.Battle.Board[i].Kind == TileKind.Fire) fireAfter++;
            Debug.Assert(fireAfter == fireBefore + 1 && fireAfter >= 1, "ApiPembuka harus langsung menambah 1 ubin Fire");
        }

        // 7) Item: tanpa makan giliran, maks 1/giliran, DaunSirih membersihkan; Sabuk maks 3; SaveData JSON roundtrip; OnWin -> GolokCiomas
        {
            var save = new SaveData();
            bool addItem1 = save.TryAddItem(ItemId.JamuSehat);
            bool addItem2 = save.TryAddItem(ItemId.DaunSirih);
            bool addItem3 = save.TryAddItem(ItemId.SambalPedas);
            Debug.Assert(addItem1 && addItem2 && addItem3, "Tambah 3 item sabuk gagal");
            bool addItem4 = save.TryAddItem(ItemId.JamuSehat);
            Debug.Assert(!addItem4 && save.sabuk.Count == SaveData.MaxSabuk, "Sabuk tidak boleh > 3");

            var run = new BantenRun(banten, save, dictionary, 20);
            Debug.Assert(run.Battle.IntermissionHealAmount == Battle.BantenIntermissionHeal && run.Battle.HasPusaka(PusakaId.KerisAksara), "Init BantenRun salah");
            run.Battle.Board[0].Locked = true;
            run.Battle.Board[1].Cracked = true;
            run.Battle.Board[2].Fog = 2;
            run.Battle.Board[3].Empty = true;
            run.Battle.PoisonTurns = 2;
            run.Battle.Current.SummonTurns = 2;
            int turnsBefore = run.Battle.Turns;
            bool usedSirih = run.UseItem(1); // DaunSirih di slot 1
            Debug.Assert(usedSirih && run.Battle.Turns == turnsBefore && !run.Battle.LastEnemyActed, "Item tidak boleh makan giliran");
            Debug.Assert(!run.Battle.Board[0].Locked && !run.Battle.Board[1].Cracked && run.Battle.Board[2].Fog == 0 && !run.Battle.Board[3].Empty && run.Battle.PoisonTurns == 0 && run.Battle.Current.SummonTurns == 0, "DaunSirih harus membersihkan semua debuff/ubin");
            bool usedSecond = run.UseItem(0);
            Debug.Assert(!usedSecond, "Tidak boleh pakai >1 item dalam satu giliran");

            run.OnWin();
            Debug.Assert(save.pusaka.Contains("GolokCiomas") && save.provinsiBebas.Contains("banten") && save.kartu.Contains("banten"), "OnWin harus menambah GolokCiomas & banten");

            // SaveStore.Parse: rusak, versi lebih baru, valid roundtrip, dan kosong (tanpa menyentuh PlayerPrefs asli)
            var dCorrupt = SaveStore.Parse("{rusak", out bool bCorrupt);
            Debug.Assert(bCorrupt && dCorrupt.v == SaveData.CurrentVersion && dCorrupt.pusaka.Contains("KerisAksara") && dCorrupt.pusaka.Count == 1, "SaveStore.Parse rusak salah");

            var dNewer = SaveStore.Parse("{\"v\":99}", out bool bNewer);
            Debug.Assert(bNewer && dNewer.v == SaveData.CurrentVersion && dNewer.pusaka.Contains("KerisAksara") && dNewer.pusaka.Count == 1, "SaveStore.Parse versi lebih baru salah");

            var validSave = new SaveData();
            validSave.pusaka.Add("GolokCiomas");
            validSave.provinsiBebas.Add("banten");
            bool addedValidItem = validSave.TryAddItem(ItemId.JamuSehat);
            Debug.Assert(addedValidItem, "Setup validSave gagal");
            var dValid = SaveStore.Parse(JsonUtility.ToJson(validSave), out bool bValid);
            Debug.Assert(!bValid && dValid.v == validSave.v && dValid.pusaka.Count == validSave.pusaka.Count && dValid.pusaka.Contains("GolokCiomas") && dValid.sabuk.Count == 1 && dValid.sabuk[0] == ItemId.JamuSehat.ToString() && dValid.provinsiBebas.Contains("banten"), "SaveStore.Parse valid roundtrip gagal");

            var dEmpty = SaveStore.Parse("", out bool bEmpty);
            Debug.Assert(!bEmpty && dEmpty.v == SaveData.CurrentVersion && dEmpty.pusaka.Contains("KerisAksara"), "SaveStore.Parse kosong salah");
        }

        // 8) TASK-009: loadout Tas Pusaka, kantong, album 38 slot, status node peta, data kartu
        {
            var sv = new SaveData();
            Debug.Assert(sv.Loadout().Count == 1 && sv.InLoadout("KerisAksara"), "Loadout awal harus Keris");
            Debug.Assert(!sv.ToggleLoadout("GolokCiomas"), "Pusaka yang belum dimiliki tidak bisa dibawa");
            Debug.Assert(sv.ToggleLoadout("KerisAksara") && sv.Loadout().Count == 0, "Ketuk Keris = keluar loadout");
            var svJson = SaveStore.Parse(JsonUtility.ToJson(sv), out _);
            Debug.Assert(svJson.Loadout().Count == 0 && svJson.loadoutDiatur, "Loadout kosong harus tersimpan");
            Debug.Assert(sv.ToggleLoadout("KerisAksara") && sv.InLoadout("KerisAksara"), "Ketuk lagi = masuk loadout");
            sv.pusaka.AddRange(new[] { "LontarAntiLowbat", "GasingTurbo", "GolokCiomas" });
            sv.ToggleLoadout("LontarAntiLowbat");
            sv.ToggleLoadout("GasingTurbo");
            Debug.Assert(!sv.ToggleLoadout("GolokCiomas") && sv.Loadout().Count == Battle.MaxPusaka, "Loadout maks 3");
            var runLo = new BantenRun(banten, sv, dictionary, 30);
            Debug.Assert(runLo.Battle.Pusaka.Count == 3 && !runLo.Battle.HasPusaka(PusakaId.GolokCiomas), "Run harus memakai loadout");

            var svWin = new SaveData();
            svWin.ToggleLoadout("KerisAksara"); // diatur, kosong
            new BantenRun(banten, svWin, dictionary, 31).OnWin();
            Debug.Assert(svWin.pusaka.Contains("GolokCiomas") && svWin.InLoadout("GolokCiomas"), "Golok baru langsung dibawa bila muat");

            var pockets = Nusantara.TasPockets(svWin, 8);
            Debug.Assert(pockets.Length == 8 && pockets[0] == "KerisAksara" && pockets[1] == "GolokCiomas" && pockets[2] == null, "Kantong Tas salah");

            int slots = 0;
            foreach (var r in Nusantara.Regions) slots += r.provinsi.Length;
            Debug.Assert(Nusantara.Regions.Length == 7 && slots == Nusantara.TotalProvinsi, "Album harus 7 halaman / 38 slot");
            Debug.Assert(Nusantara.TryFindSlot("banten", out int pg, out int sl) && pg == 0 && sl == 0 && !Nusantara.TryFindSlot("atlantis", out _, out _), "Slot album Banten salah");
            Debug.Assert(Nusantara.RegionAktif("jawa") && !Nusantara.RegionAktif("papua"), "Pilot: hanya Jawa aktif");

            Debug.Assert(Nusantara.StageState(1, 0, false, false) == NodeState.Active && Nusantara.StageState(2, 0, false, false) == NodeState.Locked, "Node awal salah");
            Debug.Assert(Nusantara.StageState(2, 2, false, true) == NodeState.Done && Nusantara.StageState(3, 2, false, true) == NodeState.Active, "Node tengah run salah");
            Debug.Assert(Nusantara.StageState(6, 0, true, false) == NodeState.Done && Nusantara.StageState(1, 0, true, true) == NodeState.Active, "Node setelah Banten bebas salah");

            var k = banten != null ? banten.kartu : null;
            Debug.Assert(k != null && banten.ibukota == "Serang" && k.hewan != null && k.hewan.Length == 2 && k.kataDaerah == "batur" && k.pusakaNama == "Golok Ciomas" && !string.IsNullOrEmpty(k.legenda), "banten.json field kartu tidak lengkap");
            Debug.Assert(Resources.Load<TextAsset>("Banten/peta_banten_data") != null && Resources.Load<Sprite>("Banten/peta_banten") != null && Resources.Load<Sprite>("Banten/komik_banten_1") != null, "Art Banten belum diimpor (menu Impor Art Banten)");
            var pd = JsonUtility.FromJson<BantenMapData>(Resources.Load<TextAsset>("Banten/peta_banten_data").text);
            Debug.Assert(pd.nodes != null && pd.nodes.Length == 6 && pd.nodes[5].stage == 6 && pd.canvas[0] == 1080f, "peta_banten_data.json harus 6 node");
        }

        Debug.Log($"RAPAL! siap: {dictionary.Count} kata dimuat, cek aturan, balancing baru, 3 pusaka, peta Jawa, Banten (12 efek + run + simpan), dan layar pilot (loadout + album + peta) lulus.");
    }

    void RestoreTimeScale()
    {
        hitStopId++;
        if (Time.timeScale != 1f) Time.timeScale = 1f;
    }

    void OnDisable() => RestoreTimeScale();
    void OnDestroy() => RestoreTimeScale();

    public void ShowTitle()
    {
        StopAllCoroutines();
        RestoreTimeScale();
        ClearFxPool();
        busy = false;
        if (isDebugMode) { save = SaveStore.Load(); run = null; } // buang save & run sementara mode debug
        isDebugMode = false;
        screenState = 0;
        HidePilotPanels();
        titlePanel.SetActive(true);
        battlePanel.SetActive(false);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        pusakaPickPanel.SetActive(false);
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        if (mapScreen != null) mapScreen.Hide();
        HidePusakaTooltip();
        if (titleHeroPuppet != null) titleHeroPuppet.ResetToStandby();
        if (titleTuyulPuppet != null) titleTuyulPuppet.ResetToStandby();
        UpdateTitleRecord();
        LayoutArenaLayers(titleBgLayers, titlePanel.GetComponent<RectTransform>(), ref lastTitleWidth, 1.0f);
    }

    public void StartBantenRun()
    {
        isDebugMode = false;
        if (save == null) save = SaveStore.Load();
        if (banten == null) banten = SaveStore.LoadProvinsi("banten");
        run = new BantenRun(banten, save, dictionary, System.Environment.TickCount);
        battle = run.Battle;
        EnterBattleScreen(false);
    }

    public void StartNewRunOnMap()
    {
        isDebugMode = false;
        run = null;
        battle = new Battle(dictionary, System.Environment.TickCount);
        ShowMap(0, true);
    }

    void RestartActiveRun()
    {
        if (run != null) { run = null; ShowTas(StartBantenRun); } // Banten: ulang lewat Tas Pusaka
        else StartNewRunOnMap();
    }

    void SaveCurrentProgress()
    {
        if (!isDebugMode && save != null) SaveStore.Save(save);
    }

    public void ShowMap(int justDefeatedStage = 0, bool instantCenter = false)
    {
        StopAllCoroutines();
        busy = false;
        screenState = 3;
        HidePilotPanels();
        if (mapScreen == null) BuildMapPanel();
        titlePanel.SetActive(false);
        battlePanel.SetActive(false);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        pusakaPickPanel.SetActive(false);
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        HidePusakaTooltip();

        if (battle == null) battle = new Battle(dictionary, System.Environment.TickCount);
        if (mapScreen != null) mapScreen.Show(battle, justDefeatedStage, instantCenter);
    }

    public void StartCurrentBattleFromMap()
    {
        if (battle == null || battle.Won || battle.Lost)
        {
            StartNewRunOnMap();
            return;
        }
        EnterBattleScreen(true);
    }

    void EnterBattleScreen(bool prepareBoard)
    {
        StopAllCoroutines();
        RestoreTimeScale();
        ClearFxPool();
        busy = false;
        screenState = 1;
        HidePilotPanels();
        titlePanel.SetActive(false);
        battlePanel.SetActive(true);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        pusakaPickPanel.SetActive(false);
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        if (mapScreen != null) mapScreen.Hide();
        HidePusakaTooltip();

        if (prepareBoard) battle.PrepareForBattle();
        picks.Clear();
        playerFill = battle.PlayerHp / (float)Mathf.Max(1, battle.PlayerMaxHp);
        enemyFill = 1f;
        parallaxValue = 0f;
        parallaxTarget = 0f;
        shakeTrauma = 0f;
        bannerRect.gameObject.SetActive(false);
        reactionBubble.gameObject.SetActive(false);
        if (attackBannerRoot != null) attackBannerRoot.gameObject.SetActive(false);
        if (rapalBannerRoot != null) rapalBannerRoot.gameObject.SetActive(false);
        if (swordSlashImg != null) swordSlashImg.gameObject.SetActive(false);

        if (heroPuppet != null) heroPuppet.ResetToStandby();
        ActivateEnemyPuppetForCurrent();
        RefreshBattleUi();
        for (int i = 0; i < Battle.Size; i++)
            StartCoroutine(DropBounceTile(i, i * 0.018f));
    }

    public void StartStage()
    {
        run = null;
        battle = new Battle(dictionary, System.Environment.TickCount);
        StartCurrentBattleFromMap();
    }

    void ShowResult(bool won)
    {
        RestoreTimeScale();
        ClearFxPool();
        screenState = 2;
        busy = false;
        HidePilotPanels();
        pausePanel.SetActive(false);
        pusakaPickPanel.SetActive(false);
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        if (mapScreen != null) mapScreen.Hide();
        HidePusakaTooltip();

        bool isBanten = run != null;
        bool newRecord = !isDebugMode && SaveRecords(won);
        resultPanel.SetActive(true);
        winVisuals.SetActive(won);
        loseVisuals.SetActive(!won);
        loseTipsBox.SetActive(!won);
        if (resultGolokBadgeGo != null) resultGolokBadgeGo.SetActive(won && isBanten);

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

        if (resultRetryButton != null)
        {
            resultRetryButton.onClick.RemoveAllListeners();
            // Banten: Coba lagi = Tas Pusaka -> stage 1
            resultRetryButton.onClick.AddListener(isBanten ? (UnityEngine.Events.UnityAction)(() => { run = null; ShowTas(StartBantenRun); }) : StartNewRunOnMap);
        }

        if (won)
        {
            resultTitleText.text = isBanten ? "BANTEN BEBAS!" : "MENANG!";
            resultTitleText.color = PaperInk;
            resultSubText.text = isBanten
                ? "Golok Ciomas masuk Tas Pusaka!"
                : "Bab 1 Jawa selesai! Jaka \"Jek\" menaklukkan semua makhluk folklor.";
            resultSubText.color = PaperInk;
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, isBanten ? 44f : 118f);
            resultRetryLabel.text = "Main lagi";
            resultSecondaryLabel.text = isBanten ? "Ke judul" : "Ke Peta";
            resultSecondaryButton.onClick.RemoveAllListeners();
            if (isBanten) resultSecondaryButton.onClick.AddListener(ShowTitle);
            else resultSecondaryButton.onClick.AddListener(() => ShowMap(0, true));
            resultRecordText.color = PaperInk;
        }
        else
        {
            string enemyName = battle.Current != null ? battle.Current.Name : "Musuh";
            int stageNum = Mathf.Min(battle.EnemyIndex + 1, battle.Enemies.Count);
            resultTitleText.text = isBanten ? "Belum berhasil..." : "Yah, kalah...";
            resultTitleText.color = NightTextCream;
            int remHp = battle.Current != null ? Mathf.Max(0, battle.Current.Hp) : 0;
            resultSubText.text = isBanten
                ? $"Topeng {enemyName} masih utuh..."
                : $"{enemyName} ({stageNum}/3) tinggal {remHp} HP lagi!";
            resultSubText.color = NightSubCream;
            resultSubText.rectTransform.anchoredPosition = new Vector2(0f, 200f);
            loseTipText.text = TipForBattle(battle);
            resultRetryLabel.text = "Coba lagi";
            resultSecondaryLabel.text = isBanten ? "Ke peta" : "Ke judul";
            resultSecondaryButton.onClick.RemoveAllListeners();
            if (isBanten) resultSecondaryButton.onClick.AddListener(() => { run = null; ShowBantenMap(); });
            else resultSecondaryButton.onClick.AddListener(ShowTitle);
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

    public void ShowPusakaPicker(string subtitle, System.Action<PusakaId> onPicked)
    {
        if (battle == null) return;
        HidePusakaTooltip();
        onPusakaPickedCallback = onPicked;

        var available = battle.AvailablePusaka();
        pusakaPickSubtitle.text = string.IsNullOrEmpty(subtitle) ? "Pilih 1 pusaka untuk Jaka \"Jek\"." : subtitle;
        pusakaPickFooter.text = $"HP Jek: {battle.PlayerHp}/{battle.PlayerMaxHp}  ·  Pusaka: {battle.Pusaka.Count}/{Battle.MaxPusaka}";

        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            bool show = i < available.Count;
            pusakaCardRoots[i].SetActive(show);
            if (!show) continue;
            var id = available[i];
            pusakaCardIds[i] = id;
            pusakaCardIcons[i].sprite = PusakaIcon(id);
            pusakaCardTitles[i].text = Battle.PusakaName(id);
            pusakaCardDescs[i].text = Battle.PusakaDescription(id);
        }

        pusakaPickPanel.SetActive(true);
    }

    void OnPusakaCardChosen(int cardIdx)
    {
        if (!pusakaPickPanel.activeSelf || cardIdx < 0 || cardIdx >= Battle.MaxPusaka) return;
        PusakaId chosen = pusakaCardIds[cardIdx];
        pusakaPickPanel.SetActive(false);
        var cb = onPusakaPickedCallback;
        onPusakaPickedCallback = null;
        cb?.Invoke(chosen);
    }

    public void ShowRewardPanel(string freedEnemyName, int interHeal, System.Action onComplete)
    {
        if (run == null || battle == null)
        {
            onComplete?.Invoke();
            return;
        }
        HidePusakaTooltip();
        onRewardCompleteCallback = onComplete;
        pendingReplaceReward = null;

        currentRewardChoices.Clear();
        var rolled = RunLogic.RollRewards(battle, rewardRng);
        for (int i = 0; i < rolled.Count && i < 3; i++)
            currentRewardChoices.Add(rolled[i]);

        string healNote = interHeal > 0 ? $" (+{interHeal} HP)" : "";
        rewardPickSubtitle.text = $"Topeng robek! {freedEnemyName} bebas!{healNote}\nPilih 1 hadiah";
        rewardPickFooter.text = $"HP Jek {battle.PlayerHp}/{battle.PlayerMaxHp} · Sabuk {run.Save.sabuk.Count}/{SaveData.MaxSabuk}";

        for (int i = 0; i < 3; i++)
        {
            bool show = i < currentRewardChoices.Count;
            rewardCardRoots[i].SetActive(show);
            if (!show) continue;
            var r = currentRewardChoices[i];
            if (!r.IsItem)
            {
                string nm = Battle.BerkahName(r.Berkah);
                rewardCardTitles[i].text = nm;
                rewardCardDescs[i].text = Battle.BerkahDescription(r.Berkah);
                rewardCardTagTexts[i].text = "BERKAH (run ini)";
                rewardCardTagBgs[i].color = BerkahTagBg;
                rewardCardIconBgs[i].color = BerkahBadgeColor(r.Berkah);
                rewardCardIconLetters[i].text = nm.Length > 0 ? nm.Substring(0, 1).ToUpper() : "B";
            }
            else
            {
                string nm = Battle.ItemName(r.Item);
                rewardCardTitles[i].text = nm;
                rewardCardDescs[i].text = Battle.ItemDescription(r.Item);
                rewardCardTagTexts[i].text = "ITEM (sabuk)";
                rewardCardTagBgs[i].color = ItemTagBg;
                rewardCardIconBgs[i].color = ItemBadgeColor(r.Item);
                rewardCardIconLetters[i].text = nm.Length > 0 ? nm.Substring(0, 1).ToUpper() : "I";
            }
        }

        rewardCardsContainer.SetActive(true);
        rewardBeltFullSubPanel.SetActive(false);
        rewardPickPanel.SetActive(true);
    }

    void OnRewardCardChosen(int cardIdx)
    {
        if (rewardPickPanel == null || !rewardPickPanel.activeSelf || run == null) return;
        if (cardIdx < 0 || cardIdx >= currentRewardChoices.Count) return;

        var chosen = currentRewardChoices[cardIdx];
        if (!chosen.IsItem)
        {
            run.ApplyReward(chosen);
            FinishRewardSelection();
            return;
        }

        run.Save.EnsureInitialized();
        if (run.Save.sabuk.Count < SaveData.MaxSabuk)
        {
            run.ApplyReward(chosen);
            SaveCurrentProgress();
            FinishRewardSelection();
            return;
        }

        // Belt is full (3/3): show sub-panel to discard 1 existing item or cancel
        pendingReplaceReward = chosen;
        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            bool has = i < run.Save.sabuk.Count;
            rewardBeltDiscardBtns[i].gameObject.SetActive(has);
            if (!has) continue;
            string rawName = run.Save.sabuk[i];
            string display = System.Enum.TryParse<ItemId>(rawName, out var parsed)
                ? $"{Battle.ItemName(parsed)} — {Battle.ItemDescription(parsed)}"
                : rawName;
            rewardBeltDiscardLabels[i].text = $"Buang: {display}";
        }
        rewardCardsContainer.SetActive(false);
        rewardBeltFullSubPanel.SetActive(true);
    }

    void OnRewardBeltDiscardChosen(int slotIdx)
    {
        if (pendingReplaceReward == null || run == null) return;
        run.ApplyReward(pendingReplaceReward, slotIdx);
        SaveCurrentProgress();
        pendingReplaceReward = null;
        FinishRewardSelection();
    }

    void OnRewardBeltReplaceCancel()
    {
        pendingReplaceReward = null;
        if (rewardBeltFullSubPanel != null) rewardBeltFullSubPanel.SetActive(false);
        if (rewardCardsContainer != null) rewardCardsContainer.SetActive(true);
    }

    void FinishRewardSelection()
    {
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        if (rewardBeltFullSubPanel != null) rewardBeltFullSubPanel.SetActive(false);
        if (rewardCardsContainer != null) rewardCardsContainer.SetActive(true);
        var cb = onRewardCompleteCallback;
        onRewardCompleteCallback = null;
        cb?.Invoke();
    }

    static Color BerkahBadgeColor(Berkah b) => b switch
    {
        Berkah.HurufEmas => Hex(0xdca63a),
        Berkah.ApiPembuka => Hex(0xd86232),
        Berkah.TamengDaun => Hex(0x5e9a54),
        Berkah.NapasPanjang => Hex(0x538ca6),
        Berkah.JamuKunyit => Hex(0xc9922e),
        Berkah.MataElang => Hex(0x74629c),
        Berkah.LidahTajam => Hex(0xb84848),
        Berkah.KocokGratis => Hex(0x8864a8),
        Berkah.AirKelapa => Hex(0x4f9a88),
        _ => GoldPaper
    };

    static Color ItemBadgeColor(ItemId id) => id switch
    {
        ItemId.JamuSehat => Hex(0x6ea34e),
        ItemId.DaunSirih => Hex(0x4b8f7a),
        ItemId.SambalPedas => Hex(0xc8452c),
        _ => ItemTagBg
    };

    // Editor verification helper so automated tests can inspect Title, Battle, Banten, Pusaka Picker, Win, Lose, and Enemy poses cleanly.
    public void DebugShowScreen(string mode)
    {
        if (mode == "title") { ShowTitle(); return; }
        if (DebugShowPilotScreen(mode)) return;
        if (mode == "banten_battle" || mode == "banten_hadiah" || mode == "banten_bebas")
        {
            isDebugMode = true;
            if (banten == null) banten = SaveStore.LoadProvinsi("banten");
            var tempSave = new SaveData();
            if (mode == "banten_battle")
            {
                tempSave.TryAddItem(ItemId.JamuSehat);
                tempSave.TryAddItem(ItemId.SambalPedas);
                run = new BantenRun(banten, tempSave, dictionary, 101);
                battle = run.Battle;
                EnterBattleScreen(false);
                battle.Board[1].Cracked = true;
                battle.Board[6].Cracked = true;
                battle.Board[10].Cracked = true;
                battle.Board[14].Fog = 2;
                battle.Current.Next = EnemyAction.Debuff;
                battle.Log = "Badak Jawa bersiap menyeruduk!";
                RefreshBattleUi();
                return;
            }
            if (mode == "banten_hadiah")
            {
                tempSave.TryAddItem(ItemId.JamuSehat);
                run = new BantenRun(banten, tempSave, dictionary, 102);
                battle = run.Battle;
                EnterBattleScreen(false);
                ShowRewardPanel("Badak Jawa", 10, () => { });
                return;
            }
            // banten_bebas
            run = new BantenRun(banten, tempSave, dictionary, 103);
            battle = run.Battle;
            battle.WordsPlayed = 24;
            battle.LongestWord = "NUSANTARA";
            battle.BestHit = 42;
            battle.TotalDamage = 415;
            battle.Turns = 28;
            run.OnWin();
            titlePanel.SetActive(false);
            battlePanel.SetActive(false);
            ShowResult(true);
            return;
        }
        isDebugMode = true;
        if (battle == null) battle = new Battle(dictionary, 42);
        if (mode == "peta_awal")
        {
            battle = new Battle(dictionary, 42);
            ShowMap(0, true);
            return;
        }
        if (mode == "peta_boss")
        {
            battle = new Battle(dictionary, 42);
            battle.EnemyIndex = 2;
            battle.AddPusaka(PusakaId.KerisAksara);
            battle.AddPusaka(PusakaId.LontarAntiLowbat);
            battle.PlayerHp = 112;
            ShowMap(0, true);
            return;
        }
        if (mode == "battle")
        {
            StartStage();
            battle.Board[5].Kind = TileKind.Fire;
            battle.Board[10].Kind = TileKind.Heal;
            picks.Clear();
            RefreshBattleUi();
            return;
        }
        if (mode == "pusaka_pilih")
        {
            StartStage();
            battle.EnemyIndex = 1;
            battle.PlayerHp = 88;
            ActivateEnemyPuppet(0);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Defeat(true);
            RefreshBattleUi();
            ShowPusakaPicker("Tuyul kalah! (+25 HP) Pilih 1 pusaka untuk Jek.", _ => { });
            return;
        }
        if (mode == "pusaka_battle")
        {
            StartStage();
            battle.EnemyIndex = 2;
            battle.PlayerHp = 94;
            battle.AddPusaka(PusakaId.KerisAksara);
            battle.AddPusaka(PusakaId.GasingTurbo);
            battle.Current.Hp = 112;
            battle.Current.Next = EnemyAction.Debuff;
            battle.Log = "Buto bersiap di Gunung Bromo!";
            // Seed a clear 5-letter word "MAKAN" + fire & heal tiles to demonstrate Keris Aksara + Gasing Turbo
            char[] demo = { 'm', 'a', 'k', 'a', 'n' };
            for (int i = 0; i < 5; i++)
            {
                battle.Board[i].Letter = demo[i];
                battle.Board[i].Kind = TileKind.Normal;
                battle.Board[i].Locked = false;
                battle.Board[i].Empty = false;
            }
            battle.Board[6].Kind = TileKind.Fire;
            battle.Board[11].Kind = TileKind.Heal;
            picks.Clear();
            picks.Add(0); picks.Add(1); picks.Add(2); picks.Add(3); picks.Add(4);
            ActivateEnemyPuppet(2);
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
            battle.TotalDamage = 255;
            battle.Turns = 15;
            titlePanel.SetActive(false);
            battlePanel.SetActive(false);
            ShowResult(true);
            return;
        }
        if (mode == "lose")
        {
            battle.EnemyIndex = 2;
            battle.Current.Hp = 42;
            battle.PlayerHp = 0;
            battle.WordsPlayed = 9;
            battle.LongestWord = "MAKA";
            battle.BestHit = 12;
            battle.TotalDamage = 88;
            battle.Turns = 11;
            titlePanel.SetActive(false);
            battlePanel.SetActive(false);
            ShowResult(false);
        }
    }

    static string TipForBattle(Battle b)
    {
        if (b == null) return "Susun kata lebih panjang untuk damage berlipat!";
        var cur = b.Current;
        if (cur != null && !string.IsNullOrEmpty(cur.Id))
        {
            if (cur.HasBuff(Effect.KebalKataPendek) || cur.HasBuff(Effect.Perisai))
                return "Kata 5+ huruf menembus perisai dan memberi damage berlipat!";
            if (cur.Debuffs != null)
            {
                foreach (var d in cur.Debuffs)
                {
                    if (d == Effect.Retak) return "Pakai ubin tanpa retak, atau bersihkan dengan Daun Sirih.";
                    if (d == Effect.KunciUbin) return "Susun kata 5+ huruf untuk langsung membuka ubin terkunci.";
                    if (d == Effect.Bisu || d == Effect.Kabut) return "Simpan Daun Sirih untuk membersihkan kabut dan mengembalikan vokal.";
                }
            }
            return "Susun kata 5+ huruf untuk damage besar dan memunculkan ubin spesial!";
        }
        if (b.EnemyIndex == 0)
            return "Saat muncul \"Nyolong Dikit!\", pakai huruf langka dulu sebelum dicuri Tuyul.";
        if (b.EnemyIndex == 1)
            return "Susun kata 5 huruf atau lebih untuk langsung membuka ubin yang kena Ghosting.";
        if ((b.LongestWord != null ? b.LongestWord.Length : 0) <= 4)
            return "Buto cuma takut kata 5+ huruf!";
        return $"Buto siap-siap Full Smash ({b.Enemies[2].Attack * Battle.SmashMultiplier} HP)! Simpan ubin api atau sembuh untuk membalas.";
    }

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
            titleRecordText.text = "Banten  ·  6 Stage";
            return;
        }
        string winInfo = bestTurns > 0 ? $"  |  Tercepat: {bestTurns} giliran" : "";
        titleRecordText.text = $"Skor terbaik: {bestDmg} damage{winInfo}";
    }

    void OnTile(int i)
    {
        if (busy || battle == null || battle.Won || battle.Lost) return;
        HidePusakaTooltip();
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
        HidePusakaTooltip();
        picks.RemoveAt(picks.Count - 1);
        RefreshBattleUi();
    }

    void OnAttack()
    {
        if (busy || battle == null || battle.Won || battle.Lost) return;
        HidePusakaTooltip();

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
        HidePusakaTooltip();
        picks.Clear();
        battle.Shuffle();
        StartCoroutine(ResolveShuffleRoutine());
    }

    void OnPusakaSlotTap(int slotIdx)
    {
        if (battle == null || slotIdx < 0 || slotIdx >= battle.Pusaka.Count)
        {
            HidePusakaTooltip();
            return;
        }
        if (openPusakaTooltipSlot == slotIdx && pusakaTooltipGo != null && pusakaTooltipGo.activeSelf)
        {
            HidePusakaTooltip();
            return;
        }

        PusakaId id = battle.Pusaka[slotIdx];
        openPusakaTooltipSlot = slotIdx;
        pusakaTooltipTimer = 3.8f;
        pusakaTooltipTitle.text = Battle.PusakaName(id);
        string desc = Battle.PusakaDescription(id);
        if (id == PusakaId.GasingTurbo)
            desc += $" (Sisa: {battle.FreeShufflesLeft})";
        pusakaTooltipDesc.text = desc;

        if (pusakaSlotRects[slotIdx] != null && pusakaTooltipRect != null)
        {
            pusakaTooltipGo.SetActive(true);
            Vector3 slotWorld = pusakaSlotRects[slotIdx].position;
            Vector3 localPos = safeRoot.InverseTransformPoint(slotWorld);
            float clampedX = Mathf.Clamp(localPos.x, -210f, 210f);
            pusakaTooltipRect.anchoredPosition = new Vector2(clampedX, localPos.y + 114f);
            StartCoroutine(Pop(pusakaTooltipRect, 1.05f));
        }
    }

    void HidePusakaTooltip()
    {
        openPusakaTooltipSlot = -1;
        pusakaTooltipTimer = 0f;
        if (pusakaTooltipGo != null) pusakaTooltipGo.SetActive(false);
    }

    void OnStageBerkahTap()
    {
        if (battle == null || run == null) return;
        if (openPusakaTooltipSlot == 99 && pusakaTooltipGo != null && pusakaTooltipGo.activeSelf)
        {
            HidePusakaTooltip();
            return;
        }
        openPusakaTooltipSlot = 99;
        pusakaTooltipTimer = 4.2f;
        pusakaTooltipTitle.text = $"Berkah Run ({battle.Berkahs.Count})";
        if (battle.Berkahs.Count == 0)
        {
            pusakaTooltipDesc.text = "Belum ada berkah. Bebaskan hewan untuk memilih berkah!";
        }
        else
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < battle.Berkahs.Count; i++)
            {
                if (i > 0) sb.Append(" · ");
                sb.Append(Battle.BerkahName(battle.Berkahs[i]));
                if (battle.Berkahs[i] == Berkah.HurufEmas && battle.GoldLetter != '\0')
                    sb.Append($" ({char.ToUpper(battle.GoldLetter)})");
            }
            pusakaTooltipDesc.text = sb.ToString();
        }
        if (pusakaTooltipRect != null)
        {
            pusakaTooltipGo.SetActive(true);
            pusakaTooltipRect.anchoredPosition = new Vector2(0f, 690f);
            StartCoroutine(Pop(pusakaTooltipRect, 1.05f));
        }
    }

    void OnSabukSlotTap(int slotIdx)
    {
        if (busy || run == null || battle == null || battle.Won || battle.Lost) return;
        HidePusakaTooltip();
        run.Save.EnsureInitialized();
        if (slotIdx < 0 || slotIdx >= run.Save.sabuk.Count) return;

        System.Enum.TryParse<ItemId>(run.Save.sabuk[slotIdx], out var usedId);
        if (run.UseItem(slotIdx))
        {
            SaveCurrentProgress();
            if (sabukSlotRects[slotIdx] != null)
                StartCoroutine(Pop(sabukSlotRects[slotIdx], 1.12f));

            switch (usedId)
            {
                case ItemId.JamuSehat:
                    StartCoroutine(FloatDamage($"+{Battle.JamuSehatHeal} HP", HeroHpFill, PaperInk, heroAnchor, 48));
                    break;
                case ItemId.DaunSirih:
                    StartCoroutine(FloatDamage("Bersih!", GoldPaper, PaperInk, heroAnchor, 48));
                    break;
                case ItemId.SambalPedas:
                    StartCoroutine(FloatDamage("Pedas! x2", SambalBadgeBg, PaperInk, heroAnchor, 48));
                    break;
            }
            RefreshBattleUi();
        }
        else
        {
            logText.text = battle.Log;
            if (sabukSlotRects[slotIdx] != null)
                StartCoroutine(Shake(sabukSlotRects[slotIdx], 8f, 0.2f));
        }
    }

    void TogglePause(bool open)
    {
        if (screenState != 1) return;
        if (pusakaPickPanel != null && pusakaPickPanel.activeSelf) return;
        if (rewardPickPanel != null && rewardPickPanel.activeSelf) return;
        HidePusakaTooltip();
        pausePanel.SetActive(open);
    }

    static bool IsRareLetter(char c)
    {
        char u = char.ToUpperInvariant(c);
        return u == 'Q' || u == 'X' || u == 'Z' || u == 'V' || u == 'F' || u == 'J' || u == 'W' || u == 'C';
    }

    static bool HasRareLetter(List<char> letters)
    {
        for (int i = 0; i < letters.Count; i++)
            if (IsRareLetter(letters[i])) return true;
        return false;
    }

    IEnumerator ResolveAttackRoutine(List<int> usedIndices, List<char> usedLetters)
    {
        busy = true;
        SetControlsInteractable(false);

        int dealt = battle.LastPlayerDamage;
        string dmgReason = battle.LastDamageInfo.Reason;
        int heal = battle.LastPlayerHeal;
        int interHeal = battle.LastIntermissionHeal;
        string defeated = battle.LastDefeatedEnemyName;
        bool enemyActed = battle.LastEnemyActed;
        int enemyDmg = battle.LastEnemyDamage;
        EnemyAction enemyAct = battle.LastEnemyAction;

        int wordLen = usedLetters.Count;
        int tier = wordLen <= 4 ? 0 : (wordLen == 5 ? 1 : (wordLen <= 7 ? 2 : 3));
        bool hasRare = HasRareLetter(usedLetters);
        Color? hitFlash = hasRare ? (Color?)RarePurple : null;

        if (heroPuppet != null) heroPuppet.Attack();
        StartCoroutine(ParallaxPulse(tier == 0 ? 0.45f : 1f, 0.34f));

        if (tier == 0) StartCoroutine(ShowAttackBanner("Sentil", hasRare, false));
        else if (tier == 1) StartCoroutine(ShowAttackBanner("Tebas!", hasRare, false));
        else if (tier == 2) StartCoroutine(ShowAttackBanner("Hantam!", hasRare, true));

        float flyScale = tier == 0 ? 0.68f : (tier == 1 ? 0.88f : 1.0f);
        for (int i = 0; i < usedIndices.Count; i++)
            StartCoroutine(FlyLetter(usedLetters[i], tiles[usedIndices[i]].GetComponent<RectTransform>(), i * 0.042f, flyScale, hasRare));

        if (tier == 0)
        {
            // 3-4 huruf Sentil: huruf kecil dilempar, musuh tersentak ringan, tanpa getar layar
            yield return new WaitForSeconds(0.24f);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Hit(true, 10f, hitFlash);
        }
        else if (tier == 1)
        {
            // 5 huruf Tebas: huruf berubah jadi pedang kertas menyabet diagonal ~0,25 dtk, getar ringan
            yield return new WaitForSeconds(0.18f);
            StartCoroutine(PlaySwordSlashRoutine(hasRare));
            yield return new WaitForSeconds(0.10f);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Hit(false, 26f, hitFlash);
            AddScreenShake(0.32f);
            StartCoroutine(ParallaxShake(0.45f, 0.18f));
        }
        else if (tier == 2)
        {
            // 6-7 huruf Hantam: tornado kertas 8-12 potongan (~0,5 dtk), musuh terpental, getar sedang
            yield return new WaitForSeconds(0.20f);
            SpawnTornadoScraps(10, hasRare);
            if (activeEnemyPuppet != null) activeEnemyPuppet.Hit(false, 74f, hitFlash);
            AddScreenShake(0.65f);
            StartCoroutine(ParallaxShake(0.95f, 0.28f));
        }
        else
        {
            // 8+ huruf Rapal!: tulisan "RAPAL!" besar emas, hit-stop ~0,15 dtk, konfeti ~1 dtk, getar kuat
            yield return new WaitForSeconds(0.22f);
            StartCoroutine(ShowRapalBanner(hasRare));
            if (activeEnemyPuppet != null) activeEnemyPuppet.Hit(false, 84f, hitFlash);
            AddScreenShake(1.0f);
            StartCoroutine(ParallaxShake(1.45f, 0.36f));
            SpawnConfetti(24, hasRare);
            yield return StartCoroutine(HitStopRoutine(0.15f));
        }

        if (hasRare) StartCoroutine(FlashPurple());

        Color dmgCol = hasRare ? RarePurpleLight : DamageYellow;
        StartCoroutine(FloatDamage("-" + dealt, dmgCol, DamageOutline, enemyAnchor, 68 + Mathf.Min(dealt, 22)));
        if (!string.IsNullOrEmpty(dmgReason))
            StartCoroutine(FloatDamage(dmgReason, PaperCard, PaperInk, enemyAnchor, 30, 82f));

        if (heal > 0)
            StartCoroutine(FloatDamage("+" + heal, HeroHpFill, PaperInk, heroAnchor, 50));

        // Topeng Senyap robek sedikit setiap kali serangan mengenai HP (musuh belum bebas)
        if (run != null && string.IsNullOrEmpty(defeated) && dealt > 0)
            DamageActiveEnemyMask();

        RefreshBattleUi();
        foreach (int idx in usedIndices)
            StartCoroutine(DropBounceTile(idx, 0.04f));

        if (!string.IsNullOrEmpty(defeated))
        {
            if (run != null)
            {
                // Banten: topeng pecah 3 potongan jatuh berputar, hewan pose standby cerah, lompat & lari keluar ke kanan!
                ShatterActiveEnemyMask();
                if (activeEnemyPuppet != null) activeEnemyPuppet.RunOff(0.8f);
                StartCoroutine(FloatDamage("Topeng robek!", RarePurpleLight, PaperInk, enemyAnchor, 48, 36f));
                StartCoroutine(ShowReaction($"{defeated} bebas!"));
                if (interHeal > 0)
                    StartCoroutine(FloatDamage("+" + interHeal, HeroHpFill, PaperInk, heroAnchor, 52));

                yield return new WaitForSeconds(1.05f);
            }
            else
            {
                HideActiveEnemyMask();
                if (activeEnemyPuppet != null) activeEnemyPuppet.Defeat(false);
                string msg = interHeal > 0 ? $"{defeated} kalah! (+{interHeal} HP)" : $"{defeated} kalah!";
                bannerText.text = msg;
                bannerRect.gameObject.SetActive(true);
                StartCoroutine(Pop(bannerRect, 1.12f));

                if (interHeal > 0)
                    StartCoroutine(FloatDamage("+" + interHeal, HeroHpFill, PaperInk, heroAnchor, 52));

                yield return new WaitForSeconds(1.05f);
                bannerRect.gameObject.SetActive(false);
            }

            if (battle.Won)
            {
                if (heroPuppet != null) heroPuppet.Special(true);
                yield return new WaitForSeconds(0.45f);
                if (run != null)
                {
                    run.OnWin();
                    SaveCurrentProgress();
                    ShowBantenEnding();
                    yield break;
                }
                ShowResult(true);
                yield break;
            }

            if (run != null)
            {
                if (run.NeedsReward)
                {
                    bool rewardDone = false;
                    ShowRewardPanel(defeated, interHeal, () => { rewardDone = true; });
                    while (!rewardDone) yield return null;
                }

                // Kembali ke Peta Banten: Jek melompat ke node berikutnya
                SetControlsInteractable(true);
                ShowBantenMap(battle.EnemyIndex);
                yield break;
            }

            int defeatedStage = battle.EnemyIndex;
            if (battle.Pusaka.Count < Battle.MaxPusaka && battle.AvailablePusaka().Count > 0)
            {
                bool pickedDone = false;
                PusakaId chosenId = default;
                string sub = interHeal > 0
                    ? $"{defeated} kalah! (+{interHeal} HP) Pilih 1 pusaka untuk Jek."
                    : $"{defeated} kalah! Pilih 1 pusaka untuk Jek.";
                ShowPusakaPicker(sub, id => { chosenId = id; pickedDone = true; });
                while (!pickedDone) yield return null;

                battle.AddPusaka(chosenId);
            }

            // Return to Java Map: defeated enemy plays Defeat, next node unlocks, Jaka hops along the road!
            ShowMap(defeatedStage, false);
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

        if (battle.LastShuffleWasFree)
            StartCoroutine(ShowReaction("Kocok gratis!"));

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
        bool isSpecialMove = act == EnemyAction.Debuff;
        Effect eff = battle.LastEnemyEffect;
        var e = battle.Current;

        if (activeEnemyPuppet != null)
        {
            if (isSpecialMove) activeEnemyPuppet.Special(false);
            else activeEnemyPuppet.Attack();
        }
        StartCoroutine(ParallaxPulse(-1f, 0.34f));

        if (isSpecialMove && e != null)
        {
            string usedName = "";
            if (e.DebuffNames != null && e.DebuffNames.Length > 0)
            {
                int prevIdx = (e.DebuffIndex - 1 + e.DebuffNames.Length * 4) % e.DebuffNames.Length;
                usedName = e.DebuffNames[prevIdx];
            }
            if (!string.IsNullOrEmpty(usedName))
                StartCoroutine(ShowReaction(usedName + "!"));
        }

        yield return new WaitForSeconds(0.20f);

        if (battle.LastTamengBlocked)
        {
            StartCoroutine(FloatDamage("Tameng Daun!", HeroHpFill, PaperInk, heroAnchor, 44));
        }
        else if (enemyDmg > 0)
        {
            if (heroPuppet != null) heroPuppet.Hit();
            StartCoroutine(ParallaxShake(1.0f, 0.28f));
            StartCoroutine(FlashRed());
            StartCoroutine(FloatDamage("-" + enemyDmg, EnemyHpFill, DamageOutline, heroAnchor, 58));
        }

        if (isSpecialMove && eff != Effect.None)
        {
            if (eff == Effect.AcakPaksa)
            {
                for (int i = 0; i < Battle.Size; i++)
                    if (!battle.Board[i].Locked) StartCoroutine(DropBounceTile(i, i * 0.012f));
            }
            else if (eff == Effect.Racun)
            {
                StartCoroutine(FloatDamage("Racun!", ShuffleBtnFill, PaperInk, heroAnchor, 42, 60f));
            }
            else if (eff != Effect.KumpulTenaga)
            {
                StartCoroutine(ParallaxShake(0.55f, 0.22f));
            }
        }

        if (battle.LastSummonDamage > 0)
            StartCoroutine(FloatDamage($"Kawanan -{battle.LastSummonDamage}", EnemyHpFill, DamageOutline, heroAnchor, 40, 62f));
        if (battle.LastPoisonDamage > 0)
            StartCoroutine(FloatDamage($"Racun -{battle.LastPoisonDamage}", ShuffleBtnFill, PaperInk, heroAnchor, 40, 112f));
        if (battle.LastRegen > 0)
            StartCoroutine(FloatDamage($"+{battle.LastRegen} HP", HeroHpFill, PaperInk, enemyAnchor, 42));

        RefreshBattleUi();
        yield return new WaitForSeconds(isSpecialMove ? 0.38f : 0.24f);
    }

    void ActivateEnemyPuppetForCurrent()
    {
        if (battle == null || battle.Current == null) return;
        var e = battle.Current;
        int puppetIdx;
        Color tint = Color.white;

        if (!string.IsNullOrEmpty(e.Id))
        {
            switch (e.Id)
            {
                case "badak":
                    puppetIdx = 1; // Genderuwo placeholder
                    tint = TintBadak;
                    break;
                case "badak_elite":
                    puppetIdx = 1; // Genderuwo placeholder (darker)
                    tint = TintBadakElite;
                    break;
                case "banteng":
                    puppetIdx = 0; // Tuyul placeholder
                    tint = TintBanteng;
                    break;
                case "kapuk_kumbang":
                    puppetIdx = 2; // Buto placeholder
                    tint = Color.white;
                    break;
                default:
                    puppetIdx = Mathf.Clamp(battle.EnemyIndex, 0, enemyPuppets.Length - 1);
                    break;
            }
        }
        else
        {
            puppetIdx = Mathf.Clamp(battle.EnemyIndex, 0, enemyPuppets.Length - 1);
        }

        ActivateEnemyPuppet(puppetIdx, tint, run != null, e.Elite);
    }

    void ActivateEnemyPuppet(int enemyIdx, Color? tintOverride = null, bool showMask = false, bool showEliteAura = false)
    {
        int clamped = Mathf.Clamp(enemyIdx, 0, enemyPuppets.Length - 1);
        activeEnemyPuppetIdx = clamped;
        activeEnemyTint = tintOverride ?? Color.white;
        maskWobbleT = -1f;
        maskBaseTilt = 0f;
        for (int i = 0; i < enemyPuppets.Length; i++)
        {
            bool active = i == clamped;
            if (enemyPuppets[i] != null)
                enemyPuppets[i].gameObject.SetActive(active);
            if (enemyMaskImages[i] != null)
            {
                enemyMaskImages[i].gameObject.SetActive(active && showMask);
                if (active && showMask)
                {
                    enemyMaskImages[i].color = Color.white;
                    enemyMaskImages[i].rectTransform.localScale = Vector3.one;
                    enemyMaskImages[i].rectTransform.localRotation = Quaternion.identity;
                    enemyMaskImages[i].rectTransform.anchoredPosition = enemyMaskHomePos[i];
                }
            }
        }
        if (enemyEliteAura != null)
            enemyEliteAura.gameObject.SetActive(showEliteAura);

        activeEnemyPuppet = enemyPuppets[clamped];
        if (activeEnemyPuppet != null)
        {
            activeEnemyPuppet.SetBaseTint(activeEnemyTint);
            activeEnemyPuppet.ResetToStandby();
            SyncEnemyTelegraphPose();
        }
    }

    void HideActiveEnemyMask()
    {
        maskWobbleT = -1f;
        for (int i = 0; i < enemyMaskImages.Length; i++)
            if (enemyMaskImages[i] != null) enemyMaskImages[i].gameObject.SetActive(false);
        if (enemyEliteAura != null) enemyEliteAura.gameObject.SetActive(false);
    }

    Vector2 ActiveMaskArenaLocalPos()
    {
        if (arenaFxLayer == null) return Vector2.zero;
        var maskImg = activeEnemyPuppetIdx >= 0 && activeEnemyPuppetIdx < enemyMaskImages.Length ? enemyMaskImages[activeEnemyPuppetIdx] : null;
        Vector3 worldPos = maskImg != null ? maskImg.rectTransform.position : (enemyAnchor != null ? enemyAnchor.position + new Vector3(0f, 180f, 0f) : Vector3.zero);
        Vector3 local = arenaFxLayer.InverseTransformPoint(worldPos);
        return new Vector2(local.x, local.y);
    }

    void DamageActiveEnemyMask()
    {
        if (battle == null || battle.Current == null) return;
        var maskImg = activeEnemyPuppetIdx >= 0 && activeEnemyPuppetIdx < enemyMaskImages.Length ? enemyMaskImages[activeEnemyPuppetIdx] : null;
        if (maskImg == null || !maskImg.gameObject.activeSelf) return;

        float hpRatio = Mathf.Clamp01(battle.Current.Hp / (float)Mathf.Max(1, battle.Current.MaxHp));
        float sc = Mathf.Lerp(0.76f, 1.0f, hpRatio);
        float alpha = Mathf.Lerp(0.45f, 1.0f, hpRatio);
        maskImg.color = new Color(1f, 1f, 1f, alpha);
        maskImg.rectTransform.localScale = new Vector3(sc, sc, 1f);
        maskBaseTilt = Random.Range(-11f, 11f);
        maskWobbleT = 0f;

        Vector2 origin = ActiveMaskArenaLocalPos();
        int count = Random.Range(1, 3); // 1-2 serpihan hitam kecil terlepas dan jatuh
        for (int i = 0; i < count; i++)
        {
            SpawnFallParticle(
                paperScrapSprite,
                TopengCharcoal,
                origin + new Vector2(Random.Range(-18f, 18f), Random.Range(-10f, 12f)),
                new Vector2(Random.Range(-90f, 90f), Random.Range(85f, 165f)),
                new Vector2(18f, 14f),
                Random.Range(-320f, 320f),
                360f,
                Random.Range(0.48f, 0.65f));
        }
    }

    void ShatterActiveEnemyMask()
    {
        Vector2 origin = ActiveMaskArenaLocalPos();
        HideActiveEnemyMask();

        Vector2[] vels =
        {
            new Vector2(-135f, 175f),
            new Vector2(15f, 215f),
            new Vector2(140f, 155f)
        };
        float[] spins = { -320f, 240f, 340f };
        for (int i = 0; i < 3; i++)
        {
            SpawnFallParticle(
                topengShardSprites[i],
                Color.white,
                origin + new Vector2((i - 1) * 16f, Random.Range(-8f, 12f)),
                vels[i],
                new Vector2(54f, 54f),
                spins[i],
                420f,
                0.85f);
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
        bool isBanten = run != null;

        playerHpLabel.text = $"JEK {battle.PlayerHp}/{battle.PlayerMaxHp}";
        int stageNum = Mathf.Min(battle.EnemyIndex + 1, battle.Enemies.Count);
        if (isBanten)
        {
            stageLabel.text = battle.Berkahs.Count > 0
                ? $"BANTEN {stageNum}/6\n★ {battle.Berkahs.Count} Berkah"
                : $"BANTEN\n{stageNum} / 6";
        }
        else
        {
            stageLabel.text = $"BAB 1 JAWA\n{stageNum} / {battle.Enemies.Count}";
        }

        if (e != null)
        {
            int shownHp = Mathf.Max(0, e.Hp);
            enemyHpLabel.fontSize = isBanten ? 25 : 29;
            enemyHpLabel.text = isBanten
                ? $"TOPENG SENYAP {shownHp}/{e.MaxHp}"
                : $"{e.Name.ToUpper()} {shownHp}/{e.MaxHp}";

            string nameLabel = e.Name.ToUpper();
            if (e.Elite) nameLabel += " · ELITE";
            else if (e.Penjaga) nameLabel += " · PENJAGA";
            intentNameText.text = nameLabel;

            if (isBanten)
            {
                bool amukActive = e.HasBuff(Effect.Amuk) && e.Hp * 2 < e.MaxHp;
                if (amukActive)
                {
                    int amukAtk = (int)System.Math.Round(e.Attack * Battle.AmukMultiplier);
                    intentAtkText.text = $"AMUK! {amukAtk}";
                    intentAtkText.color = EnemyHpText;
                }
                else
                {
                    intentAtkText.text = $"Serang {e.Attack}";
                    intentAtkText.color = PaperInk;
                }
            }
            else
            {
                string atkName = EnemyAttackNames[battle.EnemyIndex % EnemyAttackNames.Length];
                intentAtkText.text = $"{atkName} {e.Attack}";
                intentAtkText.color = PaperInk;
            }
            UpdateTelegraphLabel(e);
            RefreshBuffChipsUi(e);
        }

        for (int i = 0; i < Battle.Size; i++)
        {
            var t = battle.Board[i];
            int pickOrder = picks.IndexOf(i);
            bool picked = pickOrder >= 0;
            bool fogged = t.Fog > 0;

            Color face = PaperTile;
            Color letterCol = PaperInk;
            Color valCol = PaperInkSoft;
            Sprite iconSp = null;
            Color iconCol = Color.white;

            if (fogged)
            {
                face = PaperTileFog;
            }
            else if (t.Locked)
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

            if (tileCrackOverlays[i] != null)
                tileCrackOverlays[i].gameObject.SetActive(t.Cracked && !t.Empty && !t.Locked && !fogged);

            if (tileSpecialIcons[i] != null)
            {
                bool showIcon = iconSp != null && !t.Empty && !fogged;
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
            bool hideChar = t.Empty || t.Locked || fogged;
            tileLetters[i].text = hideChar ? "" : char.ToUpper(t.Letter).ToString();
            tileLetters[i].color = letterCol;
            if (hideChar)
            {
                tileValues[i].text = "";
            }
            else
            {
                int val = Battle.LetterValue(t.Letter);
                bool isGold = battle.GoldLetter != '\0' && t.Letter == battle.GoldLetter;
                if (isGold) val *= Battle.HurufEmasMultiplier;
                tileValues[i].text = val.ToString();
                tileValues[i].color = isGold ? TelegraphWarn : valCol;
            }

            if (picked) { tileBadges[i].text = (pickOrder + 1).ToString(); tileBadges[i].color = PaperInk; }
            else { tileBadges[i].text = ""; }
        }

        string rawWord = battle.WordOf(picks);
        string wordUpper = rawWord.ToUpper();
        bool valid = picks.Count >= Battle.MinWordLength && dictionary.Contains(rawWord);
        if (sambalBadgeGo != null) sambalBadgeGo.SetActive(battle.SambalArmed);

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
                var info = battle.DamagePreview(picks);
                int shownDmg = Mathf.Max(0, info.Final - info.ShieldAbsorb);
                damagePreviewText.text = shownDmg.ToString();

                if (!string.IsNullOrEmpty(info.Reason))
                {
                    formulaText.fontSize = 21;
                    formulaText.text = info.Reason;
                }
                else
                {
                    int baseSum = battle.BaseLetterSum(picks);
                    float lenMult = Battle.LengthBonus(picks.Count);
                    bool fire = battle.HasFireTile(picks);
                    bool keris = battle.HasPusaka(PusakaId.KerisAksara) && picks.Count >= Battle.KerisMinLength;
                    bool golok = battle.HasPusaka(PusakaId.GolokCiomas) && picks.Count >= Battle.GolokMinLength;
                    bool lidah = battle.HasBerkah(Berkah.LidahTajam) && picks.Count == Battle.LidahTajamLength;
                    string mults = $"x{lenMult:0.##}";
                    if (fire) mults += " x1.5";
                    if (keris) mults += " x1.25";
                    if (golok) mults += " x1.1";
                    if (lidah) mults += " x1.2";
                    if (battle.SambalArmed) mults += " x2";
                    formulaText.fontSize = mults.Length > 10 ? 21 : 26;
                    formulaText.text = $"{baseSum} {mults} =";
                }
            }
            else
            {
                formulaText.fontSize = 27;
                formulaText.text = picks.Count < Battle.MinWordLength ? $"min {Battle.MinWordLength} huruf" : "belum valid";
                damagePreviewText.text = "";
            }
        }

        undoButton.gameObject.SetActive(picks.Count > 0);
        attackGroup.alpha = valid ? 1f : 0.55f;
        logText.text = battle.Log;

        RefreshPusakaRowUi();
        RefreshSabukRowUi();
        RefreshShuffleBadgeUi();
    }

    void RefreshBuffChipsUi(Enemy e)
    {
        if (buffChipsBar == null || buffChipsText == null) return;
        var parts = new List<string>(5);
        if (e != null && e.Buffs != null)
        {
            for (int i = 0; i < e.Buffs.Count; i++)
            {
                Effect bf = e.Buffs[i];
                string bName = (e.BuffNames != null && i < e.BuffNames.Length && !string.IsNullOrEmpty(e.BuffNames[i]))
                    ? e.BuffNames[i]
                    : bf.ToString();
                if (bf == Effect.Perisai)
                {
                    if (e.Shield > 0) parts.Add($"{bName} {e.Shield}");
                }
                else
                {
                    parts.Add(bName);
                }
            }
        }
        if (e != null && e.SummonTurns > 0) parts.Add($"Kawanan ({e.SummonTurns})");
        if (battle != null && battle.PoisonTurns > 0) parts.Add($"Racun ({battle.PoisonTurns})");
        if (battle != null && battle.TamengReady) parts.Add("Tameng Daun");

        bool show = parts.Count > 0;
        buffChipsBar.SetActive(show);
        if (show) buffChipsText.text = string.Join("  ·  ", parts);
    }

    void RefreshSabukRowUi()
    {
        if (sabukRowGo == null) return;
        bool show = run != null;
        sabukRowGo.SetActive(show);
        if (!show) return;

        run.Save.EnsureInitialized();
        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            bool filled = i < run.Save.sabuk.Count;
            if (sabukSlotFilledGo[i] != null) sabukSlotFilledGo[i].SetActive(filled);
            if (sabukSlotEmptyGo[i] != null) sabukSlotEmptyGo[i].SetActive(!filled);
            if (!filled) continue;

            string raw = run.Save.sabuk[i];
            if (System.Enum.TryParse<ItemId>(raw, out var id))
            {
                string nm = Battle.ItemName(id);
                if (sabukSlotIconBgs[i] != null) sabukSlotIconBgs[i].color = ItemBadgeColor(id);
                if (sabukSlotIconLetters[i] != null) sabukSlotIconLetters[i].text = nm.Substring(0, 1).ToUpper();
                if (sabukSlotNames[i] != null) sabukSlotNames[i].text = nm;
            }
            else
            {
                if (sabukSlotNames[i] != null) sabukSlotNames[i].text = raw;
            }
        }
    }

    void RefreshPusakaRowUi()
    {
        if (battle == null) return;
        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            bool filled = i < battle.Pusaka.Count;
            if (pusakaSlotFilledGo[i] != null) pusakaSlotFilledGo[i].SetActive(filled);
            if (pusakaSlotEmptyGo[i] != null) pusakaSlotEmptyGo[i].SetActive(!filled);
            if (!filled) continue;

            PusakaId id = battle.Pusaka[i];
            if (pusakaSlotIcons[i] != null) pusakaSlotIcons[i].sprite = PusakaIcon(id);
            if (pusakaSlotNames[i] != null) pusakaSlotNames[i].text = Battle.PusakaName(id);
        }
    }

    void RefreshShuffleBadgeUi()
    {
        if (battle == null || shuffleFreeBadgeGo == null) return;
        bool hasFree = battle.FreeShufflesLeft > 0;
        shuffleFreeBadgeGo.SetActive(hasFree);
        if (hasFree) shuffleFreeBadgeText.text = battle.FreeShufflesLeft.ToString();
        if (shuffleSubLabel != null) shuffleSubLabel.gameObject.SetActive(hasFree);
        if (shuffleLabel != null) shuffleLabel.rectTransform.anchoredPosition = hasFree ? new Vector2(0f, 10f) : Vector2.zero;
    }

    Sprite PusakaIcon(PusakaId id) => id switch
    {
        PusakaId.KerisAksara => kerisIconSprite,
        PusakaId.LontarAntiLowbat => lontarIconSprite,
        PusakaId.GasingTurbo => gasingIconSprite,
        PusakaId.GolokCiomas => golokIconSprite,
        _ => kerisIconSprite
    };

    static string DebuffShortDesc(Effect e) => e switch
    {
        Effect.CuriHuruf => "1 huruf hilang",
        Effect.KunciUbin => "2 ubin terkunci",
        Effect.Racun => "racun 3x3 giliran",
        Effect.Bisu => "1 vokal hilang",
        Effect.Kabut => "3 ubin berkabut",
        Effect.Retak => "3 ubin retak",
        Effect.AcakPaksa => "papan diacak",
        Effect.KumpulTenaga => "siap Full Smash",
        _ => ""
    };

    void UpdateTelegraphLabel(Enemy e)
    {
        int rem = Battle.TurnsUntilAbility(e);
        if (e.Next == EnemyAction.Smash)
        {
            intentTelegraphText.text = $"AWAS: Full Smash! ({e.Attack * Battle.SmashMultiplier})";
            intentTelegraphText.color = EnemyHpText;
            intentPanelBg.color = TelegraphDangerBg;
            return;
        }

        intentPanelBg.color = PaperCard;
        if (e.Next == EnemyAction.Debuff)
        {
            if (e.NextEffect == Effect.KumpulTenaga)
            {
                intentTelegraphText.text = "Siap-siap Full Smash...";
            }
            else
            {
                string desc = DebuffShortDesc(e.NextEffect);
                intentTelegraphText.text = string.IsNullOrEmpty(desc)
                    ? $"{e.NextDebuffName}!"
                    : $"{e.NextDebuffName}! ({desc})";
            }
            intentTelegraphText.color = EnemyHpText;
            return;
        }

        intentTelegraphText.color = rem <= 1 ? EnemyHpText : TelegraphWarn;
        string abilityLabel = string.IsNullOrEmpty(e.NextDebuffName) ? "Jurus" : e.NextDebuffName;
        intentTelegraphText.text = $"{abilityLabel} dalam {rem}";
    }

    void SetControlsInteractable(bool enabled)
    {
        for (int i = 0; i < Battle.Size; i++) tiles[i].interactable = enabled;
        attackButton.interactable = enabled;
        shuffleButton.interactable = enabled;
        undoButton.interactable = enabled;
        for (int i = 0; i < SaveData.MaxSabuk; i++)
            if (sabukSlotButtons[i] != null) sabukSlotButtons[i].interactable = enabled;
    }

    void Update()
    {
        ApplySafeAreaIfNeeded();
        HandleBackButton();
        UpdatePilotToast();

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

        if (pusakaTooltipTimer > 0f)
        {
            pusakaTooltipTimer -= Time.deltaTime;
            if (pusakaTooltipTimer <= 0f) HidePusakaTooltip();
        }

        LayoutArenaLayers(battleBgLayers, arenaRect, ref lastArenaWidth, 1.0f);
        UpdateBattleParallax();
        UpdateFxPool(Time.unscaledDeltaTime);
        UpdateActiveMaskWobble(Time.deltaTime);

        var e = battle.Current;
        float targetPlayer = battle.PlayerHp / (float)battle.PlayerMaxHp;
        float targetEnemy = e == null ? 0f : Mathf.Max(0, e.Hp) / (float)e.MaxHp;
        playerFill = Mathf.MoveTowards(playerFill, targetPlayer, Time.deltaTime * 2.2f);
        enemyFill = Mathf.MoveTowards(enemyFill, targetEnemy, Time.deltaTime * 2.2f);
        playerBarFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(playerFill), 1f);
        enemyBarFill.rectTransform.anchorMin = new Vector2(1f - Mathf.Clamp01(enemyFill), 0f);

        if (enemyEliteAura != null && enemyEliteAura.gameObject.activeSelf)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4.2f);
            float s = Mathf.Lerp(0.94f, 1.08f, pulse);
            enemyEliteAura.rectTransform.localScale = new Vector3(s, s, 1f);
            enemyEliteAura.color = new Color(EliteAuraPurple.r, EliteAuraPurple.g, EliteAuraPurple.b, Mathf.Lerp(0.22f, 0.44f, pulse));
        }

        if (e != null && intentTelegraphText != null)
        {
            bool urgent = Battle.TurnsUntilAbility(e) <= 1 || e.Next != EnemyAction.Attack;
            float amp = urgent ? 0.05f : 0.025f;
            float freq = urgent ? 5.6f : 3.6f;
            float s = 1f + amp * Mathf.Sin(Time.time * freq);
            intentTelegraphText.rectTransform.localScale = new Vector3(s, s, 1f);
        }
    }

    void AddScreenShake(float amount)
    {
        shakeTrauma = Mathf.Clamp01(shakeTrauma + amount);
    }

    void UpdateActiveMaskWobble(float dt)
    {
        if (maskWobbleT < 0f) return;
        var maskImg = activeEnemyPuppetIdx >= 0 && activeEnemyPuppetIdx < enemyMaskImages.Length ? enemyMaskImages[activeEnemyPuppetIdx] : null;
        if (maskImg == null || !maskImg.gameObject.activeSelf) { maskWobbleT = -1f; return; }
        maskWobbleT += dt;
        const float dur = 0.34f;
        if (maskWobbleT >= dur)
        {
            maskWobbleT = -1f;
            maskImg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, maskBaseTilt);
            maskImg.rectTransform.anchoredPosition = enemyMaskHomePos[activeEnemyPuppetIdx];
            return;
        }
        float u = maskWobbleT / dur;
        float damp = 1f - u;
        float rot = maskBaseTilt + Mathf.Sin(u * 34f) * 14f * damp;
        maskImg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);
        maskImg.rectTransform.anchoredPosition = enemyMaskHomePos[activeEnemyPuppetIdx] + new Vector2(Mathf.Sin(u * 42f) * 5f * damp, 0f);
    }

    void UpdateBattleParallax()
    {
        float udt = Time.unscaledDeltaTime;
        parallaxValue = Mathf.MoveTowards(parallaxValue, parallaxTarget, udt * 6.5f);

        float shakeX = 0f, shakeY = 0f;
        if (shakeTrauma > 0f)
        {
            shakeTrauma = Mathf.Max(0f, shakeTrauma - 2.6f * udt);
            float sh = shakeTrauma * shakeTrauma;
            shakeTime += udt * 34f;
            shakeX = 14f * sh * Mathf.Sin(shakeTime * 1.7f);
            shakeY = 9f * sh * Mathf.Sin(shakeTime * 2.3f);
        }

        for (int i = 1; i < battleBgLayers.Length; i++)
        {
            if (battleBgLayers[i] == null) continue;
            var pos = battleBgLayers[i].anchoredPosition;
            pos.x = parallaxValue * ParallaxLayerPx[i] + shakeX * (0.25f * i);
            pos.y = shakeY * (0.18f * i);
            battleBgLayers[i].anchoredPosition = pos;
        }
        if (arenaCharsLayer != null)
        {
            var cpos = arenaCharsLayer.anchoredPosition;
            cpos.x = parallaxValue * 6.5f + shakeX;
            cpos.y = shakeY;
            arenaCharsLayer.anchoredPosition = cpos;
        }
    }

    void ClearFxPool()
    {
        for (int i = 0; i < FxPoolSize; i++)
        {
            fxPool[i].mode = FxMode.None;
            if (fxPool[i].img != null) fxPool[i].img.gameObject.SetActive(false);
        }
    }

    int AcquireFxSlot()
    {
        for (int i = 0; i < FxPoolSize; i++)
            if (fxPool[i].mode == FxMode.None && fxPool[i].img != null) return i;
        return 0;
    }

    void SpawnFallParticle(Sprite sp, Color col, Vector2 pos, Vector2 vel, Vector2 size, float spin, float gravity, float maxLife)
    {
        int i = AcquireFxSlot();
        ref var p = ref fxPool[i];
        if (p.img == null) return;
        p.mode = FxMode.Fall;
        p.life = 0f;
        p.maxLife = maxLife;
        p.pos = pos;
        p.vel = vel;
        p.spin = spin;
        p.gravity = gravity;
        p.baseColor = col;
        p.img.sprite = sp != null ? sp : paperScrapSprite;
        p.img.color = col;
        p.rt.sizeDelta = size;
        p.rt.anchoredPosition = pos;
        p.rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        p.rt.localScale = Vector3.one;
        p.img.gameObject.SetActive(true);
    }

    void SpawnTornadoScraps(int count, bool rarePurple)
    {
        if (arenaFxLayer == null || enemyAnchor == null) return;
        Vector3 loc = arenaFxLayer.InverseTransformPoint(enemyAnchor.position + new Vector3(0f, 130f, 0f));
        Vector2 center = new Vector2(loc.x, loc.y);
        for (int k = 0; k < count; k++)
        {
            int idx = AcquireFxSlot();
            ref var p = ref fxPool[idx];
            if (p.img == null) break;
            p.mode = FxMode.Tornado;
            p.life = 0f;
            p.maxLife = Random.Range(0.46f, 0.56f);
            p.center = center + new Vector2(0f, Random.Range(-65f, 30f));
            p.angle = (k / (float)count) * Mathf.PI * 2f;
            p.angVel = Random.Range(12f, 16f);
            p.radiusStart = Random.Range(95f, 135f);
            p.radiusEnd = Random.Range(24f, 48f);
            p.heightRise = Random.Range(95f, 165f);
            p.spin = Random.Range(320f, 520f);
            p.baseColor = rarePurple
                ? (k % 2 == 0 ? RarePurple : RarePurpleLight)
                : (k % 3 == 0 ? PaperCard : (k % 3 == 1 ? GoldPaper : PaperTilePicked));
            p.img.sprite = paperScrapSprite;
            p.img.color = p.baseColor;
            p.rt.sizeDelta = new Vector2(Random.Range(22f, 34f), Random.Range(14f, 22f));
            p.rt.localScale = Vector3.one;
            p.img.gameObject.SetActive(true);
        }
    }

    void SpawnConfetti(int count, bool rarePurple)
    {
        if (arenaFxLayer == null) return;
        for (int k = 0; k < count; k++)
        {
            Color col = (rarePurple && k % 2 == 0)
                ? (k % 4 == 0 ? RarePurple : RarePurpleLight)
                : ConfettiPalette[k % ConfettiPalette.Length];
            SpawnFallParticle(
                paperScrapSprite,
                col,
                new Vector2(Random.Range(-440f, 440f), Random.Range(150f, 240f)),
                new Vector2(Random.Range(-120f, 120f), Random.Range(60f, 180f)),
                new Vector2(Random.Range(18f, 28f), Random.Range(12f, 18f)),
                Random.Range(-420f, 420f),
                Random.Range(240f, 340f),
                Random.Range(0.90f, 1.15f));
        }
    }

    void UpdateFxPool(float dt)
    {
        for (int i = 0; i < FxPoolSize; i++)
        {
            ref var p = ref fxPool[i];
            if (p.mode == FxMode.None || p.img == null) continue;
            p.life += dt;
            float u = p.life / p.maxLife;
            if (u >= 1f)
            {
                p.mode = FxMode.None;
                p.img.gameObject.SetActive(false);
                continue;
            }

            if (p.mode == FxMode.Fall)
            {
                p.vel.y -= p.gravity * dt;
                p.pos.x += p.vel.x * dt;
                p.pos.y += p.vel.y * dt;
                p.rt.anchoredPosition = p.pos;
                p.rt.Rotate(0f, 0f, p.spin * dt);
                float alpha = u < 0.65f ? 1f : 1f - (u - 0.65f) / 0.35f;
                p.img.color = new Color(p.baseColor.r, p.baseColor.g, p.baseColor.b, alpha);
            }
            else if (p.mode == FxMode.Tornado)
            {
                p.angle += p.angVel * dt;
                float r = Mathf.Lerp(p.radiusStart, p.radiusEnd, u);
                float x = p.center.x + Mathf.Cos(p.angle) * r;
                float y = p.center.y + Mathf.Sin(p.angle) * (r * 0.34f) + p.heightRise * u;
                p.rt.anchoredPosition = new Vector2(x, y);
                p.rt.Rotate(0f, 0f, p.spin * dt);
                float alpha = u < 0.72f ? 1f : 1f - (u - 0.72f) / 0.28f;
                p.img.color = new Color(p.baseColor.r, p.baseColor.g, p.baseColor.b, alpha);
            }
        }
    }

    IEnumerator HitStopRoutine(float duration)
    {
        int myId = ++hitStopId;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        if (myId == hitStopId) Time.timeScale = 1f;
    }

    IEnumerator ShowAttackBanner(string label, bool rarePurple, bool emphatic)
    {
        if (attackBannerRoot == null) yield break;
        attackBannerText.text = label;
        attackBannerFace.color = rarePurple ? RarePurple : (emphatic ? GoldPaper : PaperCard);
        attackBannerText.color = rarePurple ? PaperCard : PaperInk;
        attackBannerRoot.gameObject.SetActive(true);
        float peak = emphatic ? 1.18f : 1.08f;
        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.16f)
        {
            float s = EaseOutBack(Mathf.Clamp01(k)) * peak;
            attackBannerRoot.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        attackBannerRoot.localScale = Vector3.one;
        yield return new WaitForSecondsRealtime(0.45f);
        attackBannerRoot.gameObject.SetActive(false);
    }

    IEnumerator ShowRapalBanner(bool rarePurple)
    {
        if (rapalBannerRoot == null) yield break;
        rapalBannerFace.color = rarePurple ? RarePurple : GoldPaper;
        rapalBannerText.color = rarePurple ? DamageYellow : PaperInk;
        rapalBannerRoot.gameObject.SetActive(true);
        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.20f)
        {
            float s = EaseOutBack(Mathf.Clamp01(k)) * 1.15f;
            rapalBannerRoot.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        rapalBannerRoot.localScale = Vector3.one;
        yield return new WaitForSecondsRealtime(0.75f);
        rapalBannerRoot.gameObject.SetActive(false);
    }

    IEnumerator PlaySwordSlashRoutine(bool rarePurple)
    {
        if (swordSlashImg == null || enemyAnchor == null || arenaFxLayer == null) yield break;
        Vector3 loc = arenaFxLayer.InverseTransformPoint(enemyAnchor.position + new Vector3(0f, 150f, 0f));
        Vector2 start = new Vector2(loc.x - 135f, loc.y + 115f);
        Vector2 end = new Vector2(loc.x + 125f, loc.y - 95f);
        swordSlashImg.color = rarePurple ? RarePurpleLight : Color.white;
        swordSlashImg.gameObject.SetActive(true);

        const float dur = 0.25f;
        for (float k = 0f; k < 1f; k += Time.deltaTime / dur)
        {
            float t = Mathf.Clamp01(k);
            float ease = 1f - (1f - t) * (1f - t);
            swordSlashRt.anchoredPosition = Vector2.Lerp(start, end, ease);
            swordSlashRt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(32f, -64f, ease));
            float sc = Mathf.Lerp(0.85f, 1.2f, Mathf.Sin(t * Mathf.PI));
            swordSlashRt.localScale = new Vector3(sc, sc, 1f);
            float alpha = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
            var c = rarePurple ? RarePurpleLight : Color.white;
            swordSlashImg.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }
        swordSlashImg.gameObject.SetActive(false);
    }

    IEnumerator FlashPurple()
    {
        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.22f)
        {
            flashOverlay.color = new Color(RarePurple.r, RarePurple.g, RarePurple.b, 0.16f * (1f - k));
            yield return null;
        }
        flashOverlay.color = Color.clear;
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
        if (HandlePilotBack()) return;

        if (screenState == 1)
        {
            if (rewardPickPanel != null && rewardPickPanel.activeSelf)
            {
                if (rewardBeltFullSubPanel != null && rewardBeltFullSubPanel.activeSelf)
                    OnRewardBeltReplaceCancel();
                return;
            }
            if (pusakaPickPanel != null && pusakaPickPanel.activeSelf) return;
            TogglePause(!pausePanel.activeSelf);
        }
        else if (screenState == 3)
        {
            if (mapScreen != null && mapScreen.IsPauseOpen) mapScreen.SetPauseOpen(false);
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

    IEnumerator FlyLetter(char letter, RectTransform fromTile, float delay, float scaleMult = 1f, bool rarePurple = false)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        Color faceCol = rarePurple ? RarePurple : PaperTile;
        Color txtCol = rarePurple ? PaperCard : PaperInk;
        var chip = MakePaperBox(safeRoot, faceCol, PaperBorder, 14f, 4f, -6f);
        chip.raycastTarget = false;
        var rt = chip.transform.parent.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(82f * scaleMult, 82f * scaleMult);
        var txt = MakeText(chip.rectTransform, letter.ToString(), Mathf.RoundToInt(48f * scaleMult), txtCol, true);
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

    IEnumerator FloatDamage(string label, Color fillCol, Color outlineCol, RectTransform anchor, int fontSize, float extraY = 0f)
    {
        var txt = MakeText(arenaFxLayer, label, fontSize, fillCol, true);
        var ol = txt.gameObject.AddComponent<Outline>();
        ol.effectColor = outlineCol;
        ol.effectDistance = new Vector2(3.5f, -3.5f);
        var rt = txt.rectTransform;
        rt.sizeDelta = new Vector2(460f, 120f);
        rt.position = anchor.position + new Vector3(0f, 220f + extraY, 0f);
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
        kerisIconSprite = BantenArt("keris_aksara") ?? MakeKerisPaperIcon(96);
        lontarIconSprite = MakeLontarPaperIcon(96);
        gasingIconSprite = MakeGasingPaperIcon(96);
        golokIconSprite = BantenArt("golok_ciomas") ?? MakeGolokPaperIcon(96);
        crackOverlaySprite = MakePaperCrackSprite(96);
        topengSenyapSprite = MakeTopengSenyapSprite(96);
        paperSwordSprite = MakePaperSwordSprite(160, 48);
        paperScrapSprite = MakePaperScrapSprite(28, 20);
        for (int i = 0; i < 3; i++) topengShardSprites[i] = MakeTopengShardSprite(64, i);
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
        BuildPusakaTooltip();
        BuildPusakaPickPanel();
        BuildRewardPickPanel();
        BuildPausePanel();
        BuildPilotPanels();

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
        var titleTxt = MakeText(ribbon.body.transform, "RAPAL!", 78, PaperInk, true);
        Stretch(titleTxt.rectTransform, 14f);

        // Subtitle paper tag tucked beneath main ribbon
        var subCard = MakePaperBox(titlePanel.transform, PaperCardAlt, PaperBorder, 16f, 5f, -6f);
        subCard.raycastTarget = false;
        Place(subCard.transform.parent.GetComponent<RectTransform>(), 0f, 520f, 620f, 64f);
        var subTxt = MakeText(subCard.transform, "Jaka \"Jek\"  ·  Penjaga Kata Nusantara", 28, PaperInk, true);
        Stretch(subTxt.rectTransform);

        // Tactile Paper "MAIN" button + record strip in bottom tray
        MakePaperButton(tray.transform, "MAIN", 0f, 112f, 840f, 134f, AttackBtnFill, AttackBtnBorder, Color.white, 56, OnMainPressed);
        MakePaperButton(tray.transform, "Komik", -215f, -150f, 400f, 96f, MenuBtnFill, PaperBorder, PaperInk, 40,
            () => ShowKomik(() => { if (save != null && !save.komikPembuka) { save.komikPembuka = true; SaveCurrentProgress(); } ShowTitle(); }));
        MakePaperButton(tray.transform, "Album", 215f, -150f, 400f, 96f, GoldPaper, PaperBorder, PaperInk, 40, () => ShowAlbum(ShowTitle));

        var recCard = MakePaperBox(tray.transform, PaperCard, PaperBorder, 16f, 4f, -6f);
        recCard.raycastTarget = false;
        Place(recCard.transform.parent.GetComponent<RectTransform>(), 0f, -30f, 840f, 64f);
        titleRecordText = MakeText(recCard.transform, "", 28, PaperInkSoft, true);
        Stretch(titleRecordText.rectTransform, 16f);
    }

    void BuildMapPanel()
    {
        var mapGo = new GameObject("MapPanel", typeof(RectTransform), typeof(MapScreen));
        mapGo.transform.SetParent(safeRoot, false);
        mapScreen = mapGo.GetComponent<MapScreen>();
        mapScreen.Initialize(new MapScreen.Assets
        {
            fontBold = fontBold,
            fontRegular = fontRegular,
            square = square,
            circle = circle,
            paperCard = paperCardSprite,
            paperCardFlat = paperCardFlatSprite,
            paperBar = paperBarSprite,
            ribbonTailL = ribbonTailLeftSprite,
            ribbonTailR = ribbonTailRightSprite,
            padlock = padlockIconSprite,
            dashedSlot = dashedSlotSprite,
            mapTiles = mapTileSprites,
            pusakaIcon = PusakaIcon,
            heroPrefab = heroPaperPrefab,
            tuyulPrefab = tuyulPaperPrefab,
            genderuwoPrefab = genderuwoPaperPrefab,
            butoPrefab = butoPaperPrefab,
        }, StartCurrentBattleFromMap, StartNewRunOnMap, ShowTitle);
        mapGo.SetActive(false);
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

        playerHpLabel = MakeText(leftCol.transform, "JEK 100/100", 29, HeroHpText, true);
        playerHpLabel.alignment = TextAnchor.MiddleLeft;
        playerHpLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
        playerBarFill = MakePaperHpBar(leftCol.transform, HeroHpFill);

        stageLabel = MakeText(barCard.transform, "BANTEN\n1 / 6", 25, PaperInk, true);
        stageLabel.lineSpacing = 0.95f;
        stageLabel.raycastTarget = true;
        var stageBtn = stageLabel.gameObject.AddComponent<Button>();
        stageBtn.transition = Selectable.Transition.None;
        stageBtn.onClick.AddListener(OnStageBerkahTap);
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

        enemyHpLabel = MakeText(rightCol.transform, "TUYUL 45/45", 29, EnemyHpText, true);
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
        le.preferredHeight = 456f;
        le.minHeight = 360f;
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

        // Pulsing purple aura behind elite enemies
        enemyEliteAura = MakeImage(enemyAnchor, circle, EliteAuraPurple);
        enemyEliteAura.name = "EliteAura";
        enemyEliteAura.raycastTarget = false;
        var auraRt = enemyEliteAura.rectTransform;
        auraRt.anchorMin = auraRt.anchorMax = new Vector2(0.5f, 0f);
        auraRt.pivot = new Vector2(0.5f, 0.5f);
        auraRt.anchoredPosition = new Vector2(0f, 140f);
        auraRt.sizeDelta = new Vector2(280f, 280f);
        enemyEliteAura.gameObject.SetActive(false);

        enemyPuppets[0] = InstantiatePaperPuppet(tuyulPaperPrefab, enemyAnchor, 1.0f);
        enemyPuppets[1] = InstantiatePaperPuppet(genderuwoPaperPrefab, enemyAnchor, 0.94f);
        enemyPuppets[2] = InstantiatePaperPuppet(butoPaperPrefab, enemyAnchor, 0.84f);
        float[] maskYRatio = { 0.72f, 0.74f, 0.74f };
        for (int i = 0; i < enemyPuppets.Length; i++)
        {
            if (enemyPuppets[i] != null)
            {
                enemyPuppets[i].gameObject.SetActive(i == 0);
                var p = enemyPuppets[i];
                Transform maskParent = p.visualRoot != null ? (Transform)p.visualRoot : p.transform;
                var maskImg = MakeImage(maskParent, topengSenyapSprite, Color.white);
                maskImg.name = "TopengSenyapPlaceholder";
                maskImg.raycastTarget = false;
                maskImg.preserveAspect = true;
                var mrt = maskImg.rectTransform;
                float maskW = p.displaySize.x * 0.35f;
                mrt.anchorMin = mrt.anchorMax = new Vector2(0.5f, 0f);
                mrt.pivot = new Vector2(0.5f, 0.5f);
                enemyMaskHomePos[i] = new Vector2(0f, p.displaySize.y * maskYRatio[i]);
                mrt.anchoredPosition = enemyMaskHomePos[i];
                mrt.sizeDelta = new Vector2(maskW, maskW * 1.12f);
                maskImg.gameObject.SetActive(false);
                enemyMaskImages[i] = maskImg;
            }
        }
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

        // Pre-allocated pool of 36 paper FX particles (tornado, confetti, topeng shreds/shards)
        for (int i = 0; i < FxPoolSize; i++)
        {
            var pImg = MakeImage(arenaFxLayer, paperScrapSprite, Color.white);
            pImg.name = "FxScrap_" + i;
            pImg.raycastTarget = false;
            pImg.preserveAspect = true;
            pImg.gameObject.SetActive(false);
            fxPool[i].img = pImg;
            fxPool[i].rt = pImg.rectTransform;
            fxPool[i].mode = FxMode.None;
        }

        // Procedural paper sword for Tebas (5 letters)
        swordSlashImg = MakeImage(arenaFxLayer, paperSwordSprite, Color.white);
        swordSlashImg.name = "PaperSwordSlash";
        swordSlashImg.raycastTarget = false;
        swordSlashImg.preserveAspect = true;
        swordSlashRt = swordSlashImg.rectTransform;
        Place(swordSlashRt, 0f, 0f, 240f, 72f);
        swordSlashImg.gameObject.SetActive(false);

        // Small attack tier banner ("Sentil", "Tebas!", "Hantam!")
        attackBannerFace = MakePaperBox(arenaFxLayer, PaperCard, PaperBorder, 14f, 4f, -6f);
        attackBannerFace.raycastTarget = false;
        attackBannerRoot = attackBannerFace.transform.parent.GetComponent<RectTransform>();
        attackBannerRoot.gameObject.name = "AttackTierBanner";
        Place(attackBannerRoot, 0f, 152f, 260f, 64f);
        attackBannerText = MakeText(attackBannerFace.transform, "", 34, PaperInk, true);
        Stretch(attackBannerText.rectTransform, 8f);
        attackBannerRoot.gameObject.SetActive(false);

        // Big gold "RAPAL!" banner (8+ letters)
        rapalBannerFace = MakePaperBox(arenaFxLayer, GoldPaper, PaperBorder, 20f, 7f, -10f);
        rapalBannerFace.raycastTarget = false;
        rapalBannerRoot = rapalBannerFace.transform.parent.GetComponent<RectTransform>();
        rapalBannerRoot.gameObject.name = "RapalBigBanner";
        Place(rapalBannerRoot, 0f, 52f, 520f, 134f);
        rapalBannerText = MakeText(rapalBannerFace.transform, "RAPAL!", 86, PaperInk, true);
        var rapalOl = rapalBannerText.gameObject.AddComponent<Outline>();
        rapalOl.effectColor = PaperCard;
        rapalOl.effectDistance = new Vector2(3f, -3f);
        Stretch(rapalBannerText.rectTransform, 10f);
        rapalBannerRoot.gameObject.SetActive(false);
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
        intentWrap.transform.parent.gameObject.AddComponent<LayoutElement>().preferredHeight = 66f;

        var intentH = intentWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
        intentH.padding = new RectOffset(20, 20, 6, 6);
        intentH.spacing = 12f;
        intentH.childControlWidth = true;
        intentH.childControlHeight = true;
        intentH.childForceExpandWidth = false;

        intentNameText = MakeText(intentWrap.transform, "BADAK JAWA", 28, EnemyHpText, true);
        intentNameText.alignment = TextAnchor.MiddleLeft;
        intentNameText.resizeTextForBestFit = true;
        intentNameText.resizeTextMinSize = 17;
        intentNameText.resizeTextMaxSize = 28;
        intentNameText.gameObject.AddComponent<LayoutElement>().preferredWidth = 300f;

        intentAtkText = MakeText(intentWrap.transform, "Serang 7", 27, PaperInk, true);
        intentAtkText.alignment = TextAnchor.MiddleLeft;
        intentAtkText.resizeTextForBestFit = true;
        intentAtkText.resizeTextMinSize = 18;
        intentAtkText.resizeTextMaxSize = 27;
        intentAtkText.gameObject.AddComponent<LayoutElement>().preferredWidth = 155f;

        intentTelegraphText = MakeText(intentWrap.transform, "Seruduk Cula dalam 1", 26, TelegraphWarn, true);
        intentTelegraphText.alignment = TextAnchor.MiddleRight;
        intentTelegraphText.resizeTextForBestFit = true;
        intentTelegraphText.resizeTextMinSize = 17;
        intentTelegraphText.resizeTextMaxSize = 26;
        intentTelegraphText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        // Passive buff & status chip strip (Kulit Baja 12 · Kawanan · Amuk)
        var buffCard = MakePaperBox(mid.transform, BuffChipBg, PaperBorder, 12f, 3f, -4f);
        buffCard.raycastTarget = false;
        buffChipsBar = buffCard.transform.parent.gameObject;
        buffChipsBar.name = "BuffChipsBar";
        buffChipsBar.AddComponent<LayoutElement>().preferredHeight = 32f;
        buffChipsText = MakeText(buffCard.transform, "", 21, PaperInk, true);
        Stretch(buffChipsText.rectTransform, 8f);
        buffChipsBar.SetActive(false);

        // Word preview cardstock strip
        var wordCard = MakePaperBox(mid.transform, PaperCardAlt, PaperBorder, 16f, 4f, -6f);
        wordRowRect = wordCard.transform.parent.GetComponent<RectTransform>();
        wordRowRect.gameObject.AddComponent<LayoutElement>().preferredHeight = 76f;

        var wordH = wordCard.gameObject.AddComponent<HorizontalLayoutGroup>();
        wordH.padding = new RectOffset(20, 14, 6, 6);
        wordH.spacing = 10f;
        wordH.childAlignment = TextAnchor.MiddleCenter;
        wordH.childControlWidth = true;
        wordH.childControlHeight = true;
        wordH.childForceExpandWidth = false;

        wordDisplayText = MakeText(wordCard.transform, "", 54, PaperInk, true);
        wordDisplayText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        formulaText = MakeText(wordCard.transform, "", 25, PaperInkSoft, true);
        formulaText.resizeTextForBestFit = true;
        formulaText.resizeTextMinSize = 16;
        formulaText.resizeTextMaxSize = 26;
        formulaText.gameObject.AddComponent<LayoutElement>().preferredWidth = 224f;

        // Sambal Pedas x2 badge beside damage preview
        var sambalCard = MakePaperBox(wordCard.transform, SambalBadgeBg, PaperBorder, 10f, 3f, -4f);
        sambalCard.raycastTarget = false;
        sambalBadgeGo = sambalCard.transform.parent.gameObject;
        sambalBadgeGo.name = "SambalBadge";
        var sLe = sambalBadgeGo.AddComponent<LayoutElement>();
        sLe.preferredWidth = 64f;
        sLe.preferredHeight = 46f;
        var sambalTxt = MakeText(sambalCard.transform, "x2", 26, PaperCard, true);
        Stretch(sambalTxt.rectTransform);
        sambalBadgeGo.SetActive(false);

        damagePreviewText = MakeText(wordCard.transform, "", 52, EnemyHpText, true);
        damagePreviewText.gameObject.AddComponent<LayoutElement>().preferredWidth = 86f;

        undoButton = MakeInlinePaperButton(wordCard.transform, "Hapus", 122f, 58f, MenuBtnFill, PaperBorder, PaperInk, 25, OnUndo);

        logText = MakeText(mid.transform, "", 24, PaperInkSoft, false);
        logText.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

        // 3 Live Pusaka cardstock slots (TASK-005): tap filled slot for paper tooltip
        var pusakaRow = new GameObject("PusakaRow", typeof(RectTransform));
        pusakaRow.transform.SetParent(mid.transform, false);
        pusakaRow.AddComponent<LayoutElement>().preferredHeight = 62f;
        var pH = pusakaRow.AddComponent<HorizontalLayoutGroup>();
        pH.spacing = 12f;
        pH.childControlWidth = true;
        pH.childControlHeight = true;
        pH.childForceExpandWidth = true;

        for (int i = 0; i < Battle.MaxPusaka; i++)
            BuildLivePusakaSlot(pusakaRow.transform, i);

        // 3 Live Sabuk Item cardstock slots (TASK-008b): tap to use item without spending turn
        sabukRowGo = new GameObject("SabukRow", typeof(RectTransform));
        sabukRowGo.transform.SetParent(mid.transform, false);
        sabukRowGo.AddComponent<LayoutElement>().preferredHeight = 62f;
        var sbH = sabukRowGo.AddComponent<HorizontalLayoutGroup>();
        sbH.spacing = 10f;
        sbH.childControlWidth = true;
        sbH.childControlHeight = true;
        sbH.childForceExpandWidth = false;

        var sabukTag = MakeText(sabukRowGo.transform, "SABUK", 22, PaperInkSoft, true);
        sabukTag.alignment = TextAnchor.MiddleLeft;
        var stLe = sabukTag.gameObject.AddComponent<LayoutElement>();
        stLe.preferredWidth = 88f;
        stLe.flexibleWidth = 0f;

        for (int i = 0; i < SaveData.MaxSabuk; i++)
            BuildLiveSabukSlot(sabukRowGo.transform, i);
        sabukRowGo.SetActive(false);
    }

    void BuildLivePusakaSlot(Transform parent, int slotIdx)
    {
        var slotRoot = new GameObject("PusakaSlot_" + slotIdx, typeof(RectTransform));
        slotRoot.transform.SetParent(parent, false);
        slotRoot.AddComponent<LayoutElement>().flexibleWidth = 1f;
        pusakaSlotRects[slotIdx] = slotRoot.GetComponent<RectTransform>();

        // Empty dashed paper slot
        var emptySlot = MakeImage(slotRoot.transform, dashedSlotSprite, PaperBorder);
        emptySlot.name = "Empty";
        emptySlot.raycastTarget = false;
        Stretch(emptySlot.rectTransform);
        var emptyLbl = MakeText(emptySlot.transform, $"Pusaka {slotIdx + 1}", 23, PaperInkSoft, true);
        Stretch(emptyLbl.rectTransform);
        pusakaSlotEmptyGo[slotIdx] = emptySlot.gameObject;

        // Filled clickable cardstock slot
        var filledGo = new GameObject("Filled", typeof(RectTransform));
        filledGo.transform.SetParent(slotRoot.transform, false);
        Stretch(filledGo.GetComponent<RectTransform>());
        pusakaSlotFilledGo[slotIdx] = filledGo;

        var shadow = MakeSlicedPaper(filledGo.transform, paperCardFlatSprite, PaperShadow, 14f);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(4f, -6f);
        sRt.offsetMax = new Vector2(4f, -6f);

        var face = MakeSlicedPaper(filledGo.transform, paperCardSprite, PaperCard, 14f);
        face.name = "Face";
        Stretch(face.rectTransform);

        var btn = filledGo.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = face;
        int captured = slotIdx;
        btn.onClick.AddListener(() => OnPusakaSlotTap(captured));

        var press = filledGo.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = new Vector2(4f, -6f);
        press.pressedFaceShift = new Vector2(2f, -3f);

        var h = face.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(10, 10, 6, 6);
        h.spacing = 8f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        var icon = MakeImage(face.transform, kerisIconSprite, Color.white);
        icon.raycastTarget = false;
        icon.preserveAspect = true;
        var ile = icon.gameObject.AddComponent<LayoutElement>();
        ile.preferredWidth = 46f;
        ile.preferredHeight = 46f;
        pusakaSlotIcons[slotIdx] = icon;

        var txt = MakeText(face.transform, "", 21, PaperInk, true);
        txt.alignment = TextAnchor.MiddleLeft;
        txt.lineSpacing = 0.88f;
        var tle = txt.gameObject.AddComponent<LayoutElement>();
        tle.flexibleWidth = 1f;
        tle.preferredHeight = 56f;
        pusakaSlotNames[slotIdx] = txt;

        filledGo.SetActive(false);
    }

    void BuildLiveSabukSlot(Transform parent, int slotIdx)
    {
        var slotRoot = new GameObject("SabukSlot_" + slotIdx, typeof(RectTransform));
        slotRoot.transform.SetParent(parent, false);
        slotRoot.AddComponent<LayoutElement>().flexibleWidth = 1f;
        sabukSlotRects[slotIdx] = slotRoot.GetComponent<RectTransform>();

        var emptySlot = MakeImage(slotRoot.transform, dashedSlotSprite, PaperBorder);
        emptySlot.name = "Empty";
        emptySlot.raycastTarget = false;
        Stretch(emptySlot.rectTransform);
        var emptyLbl = MakeText(emptySlot.transform, $"Item {slotIdx + 1}", 20, PaperInkSoft, true);
        Stretch(emptyLbl.rectTransform);
        sabukSlotEmptyGo[slotIdx] = emptySlot.gameObject;

        var filledGo = new GameObject("Filled", typeof(RectTransform));
        filledGo.transform.SetParent(slotRoot.transform, false);
        Stretch(filledGo.GetComponent<RectTransform>());
        sabukSlotFilledGo[slotIdx] = filledGo;

        var shadow = MakeSlicedPaper(filledGo.transform, paperCardFlatSprite, PaperShadow, 14f);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(4f, -6f);
        sRt.offsetMax = new Vector2(4f, -6f);

        var face = MakeSlicedPaper(filledGo.transform, paperCardSprite, PaperCard, 14f);
        face.name = "Face";
        Stretch(face.rectTransform);

        var btn = filledGo.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = face;
        int captured = slotIdx;
        btn.onClick.AddListener(() => OnSabukSlotTap(captured));
        sabukSlotButtons[slotIdx] = btn;

        var press = filledGo.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = new Vector2(4f, -6f);
        press.pressedFaceShift = new Vector2(2f, -3f);

        var h = face.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(8, 8, 4, 4);
        h.spacing = 8f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        var iconWrap = new GameObject("Badge", typeof(RectTransform));
        iconWrap.transform.SetParent(face.transform, false);
        var iwLe = iconWrap.AddComponent<LayoutElement>();
        iwLe.preferredWidth = 40f;
        iwLe.preferredHeight = 40f;
        var icFill = MakeImage(iconWrap.transform, circle, ItemTagBg);
        icFill.raycastTarget = false;
        Stretch(icFill.rectTransform);
        sabukSlotIconBgs[slotIdx] = icFill;
        var icTxt = MakeText(icFill.transform, "J", 24, PaperCard, true);
        Stretch(icTxt.rectTransform);
        sabukSlotIconLetters[slotIdx] = icTxt;

        var txt = MakeText(face.transform, "", 20, PaperInk, true);
        txt.alignment = TextAnchor.MiddleLeft;
        txt.lineSpacing = 0.88f;
        txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 15;
        txt.resizeTextMaxSize = 20;
        var tle = txt.gameObject.AddComponent<LayoutElement>();
        tle.flexibleWidth = 1f;
        tle.preferredHeight = 48f;
        sabukSlotNames[slotIdx] = txt;

        filledGo.SetActive(false);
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

            // Thin dark-brown crack overlay for Cracked tiles
            var crackImg = MakeImage(face.rectTransform, crackOverlaySprite, Color.white);
            crackImg.name = "CrackOverlay";
            crackImg.raycastTarget = false;
            Stretch(crackImg.rectTransform, 6f);
            crackImg.gameObject.SetActive(false);
            tileCrackOverlays[i] = crackImg;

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
        shuffleLabel = shuffleButton.GetComponentInChildren<Text>();
        var shuffleFace = shuffleButton.transform.Find("Face");
        if (shuffleFace != null)
        {
            shuffleSubLabel = MakeText(shuffleFace, "GRATIS", 19, DamageYellow, true);
            Place(shuffleSubLabel.rectTransform, 0f, -29f, 180f, 28f);
            shuffleSubLabel.gameObject.SetActive(false);

            // Paper gold badge at top-right corner showing remaining Gasing Turbo free shuffles
            var badgeRoot = new GameObject("FreeShuffleBadge", typeof(RectTransform));
            badgeRoot.transform.SetParent(shuffleFace, false);
            var bRt = badgeRoot.GetComponent<RectTransform>();
            bRt.anchorMin = bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(0.5f, 0.5f);
            bRt.anchoredPosition = new Vector2(-6f, -4f);
            bRt.sizeDelta = new Vector2(48f, 48f);

            var bSh = MakeImage(badgeRoot.transform, circle, PaperShadowStrong);
            bSh.raycastTarget = false;
            Place(bSh.rectTransform, 3f, -4f, 48f, 48f);

            var bBorder = MakeImage(badgeRoot.transform, circle, PaperBorder);
            bBorder.raycastTarget = false;
            Place(bBorder.rectTransform, 0f, 0f, 48f, 48f);

            var bFill = MakeImage(badgeRoot.transform, circle, GoldPaper);
            bFill.raycastTarget = false;
            Place(bFill.rectTransform, 0f, 0f, 40f, 40f);

            shuffleFreeBadgeText = MakeText(bFill.transform, "2", 26, PaperInk, true);
            Stretch(shuffleFreeBadgeText.rectTransform);
            shuffleFreeBadgeGo = badgeRoot;
            badgeRoot.SetActive(false);
        }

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

        // Golok Ciomas paper medallion shown when Banten is freed
        var golokCard = MakePaperBox(root.transform, PaperCard, PaperBorder, 18f, 5f, -7f);
        golokCard.raycastTarget = false;
        resultGolokBadgeGo = golokCard.transform.parent.gameObject;
        resultGolokBadgeGo.name = "ResultGolokBadge";
        Place(resultGolokBadgeGo.GetComponent<RectTransform>(), 0f, 146f, 128f, 128f);
        var golokImg = MakeImage(golokCard.transform, golokIconSprite, Color.white);
        golokImg.raycastTarget = false;
        golokImg.preserveAspect = true;
        Place(golokImg.rectTransform, 0f, 0f, 98f, 98f);
        resultGolokBadgeGo.SetActive(false);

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

        resultRetryButton = MakePaperButton(root.transform, "Main lagi", 0f, -526f, 760f, 120f, AttackBtnFill, AttackBtnBorder, PaperCard, 46, RestartActiveRun);
        resultRetryLabel = resultRetryButton.GetComponentInChildren<Text>();

        resultSecondaryButton = MakePaperButton(root.transform, "Ke judul", 0f, -668f, 760f, 106f, MenuBtnFill, PaperBorder, PaperInk, 40, ShowTitle);
        resultSecondaryLabel = resultSecondaryButton.GetComponentInChildren<Text>();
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

    void BuildPusakaTooltip()
    {
        var card = MakePaperBox(safeRoot, PaperCard, PaperBorder, 18f, 6f, -9f);
        card.raycastTarget = false;
        pusakaTooltipRect = card.transform.parent.GetComponent<RectTransform>();
        pusakaTooltipGo = pusakaTooltipRect.gameObject;
        pusakaTooltipGo.name = "PusakaTooltip";
        Place(pusakaTooltipRect, 0f, 0f, 640f, 134f);

        var v = card.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(24, 24, 14, 14);
        v.spacing = 4f;
        v.childAlignment = TextAnchor.MiddleLeft;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        pusakaTooltipTitle = MakeText(card.transform, "", 28, PaperInk, true);
        pusakaTooltipTitle.alignment = TextAnchor.MiddleLeft;
        pusakaTooltipTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

        pusakaTooltipDesc = MakeText(card.transform, "", 25, PaperInkSoft, false);
        pusakaTooltipDesc.alignment = TextAnchor.MiddleLeft;
        pusakaTooltipDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;

        pusakaTooltipGo.SetActive(false);
    }

    void BuildPusakaPickPanel()
    {
        pusakaPickPanel = MakeImage(safeRoot, square, new Color(0.16f, 0.10f, 0.06f, 0.76f)).gameObject;
        pusakaPickPanel.name = "PusakaPickPanel";
        Stretch(pusakaPickPanel.GetComponent<RectTransform>());

        var board = MakePaperBox(pusakaPickPanel.transform, PaperBgCream, PaperBorder, 24f, 8f, -12f);
        var boardRt = board.transform.parent.GetComponent<RectTransform>();
        Place(boardRt, 0f, -18f, 956f, 1210f);

        var ribbon = BuildPaperRibbon(board.transform, 0f, 592f, 670f, 114f, PaperCard, RibbonTailRed);
        var ribbonTxt = MakeText(ribbon.body.transform, "PILIH PUSAKA", 54, PaperInk, true);
        Stretch(ribbonTxt.rectTransform, 10f);

        pusakaPickSubtitle = MakeText(board.transform, "Pilih 1 pusaka untuk Jek.", 29, PaperInkSoft, true);
        Place(pusakaPickSubtitle.rectTransform, 0f, 476f, 868f, 76f);

        var stack = new GameObject("PusakaCards", typeof(RectTransform));
        stack.transform.SetParent(board.transform, false);
        Place(stack.GetComponent<RectTransform>(), 0f, -14f, 868f, 834f);

        var vlg = stack.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 24f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        for (int i = 0; i < Battle.MaxPusaka; i++)
            BuildPusakaChoiceCard(stack.transform, i);

        var footerBox = MakePaperBox(board.transform, PaperCardAlt, PaperBorder, 16f, 4f, -6f);
        footerBox.raycastTarget = false;
        Place(footerBox.transform.parent.GetComponent<RectTransform>(), 0f, -522f, 868f, 66f);
        pusakaPickFooter = MakeText(footerBox.transform, "", 26, PaperInkSoft, true);
        Stretch(pusakaPickFooter.rectTransform, 12f);

        pusakaPickPanel.SetActive(false);
    }

    void BuildRewardPickPanel()
    {
        rewardPickPanel = MakeImage(safeRoot, square, new Color(0.16f, 0.10f, 0.06f, 0.76f)).gameObject;
        rewardPickPanel.name = "RewardPickPanel";
        Stretch(rewardPickPanel.GetComponent<RectTransform>());

        var board = MakePaperBox(rewardPickPanel.transform, PaperBgCream, PaperBorder, 24f, 8f, -12f);
        var boardRt = board.transform.parent.GetComponent<RectTransform>();
        Place(boardRt, 0f, -18f, 956f, 1240f);

        var ribbon = BuildPaperRibbon(board.transform, 0f, 606f, 670f, 114f, PaperCard, RibbonTailRed);
        var ribbonTxt = MakeText(ribbon.body.transform, "PILIH HADIAH", 54, PaperInk, true);
        Stretch(ribbonTxt.rectTransform, 10f);

        rewardPickSubtitle = MakeText(board.transform, "Topeng robek! Pilih 1 hadiah", 28, PaperInkSoft, true);
        rewardPickSubtitle.lineSpacing = 1.05f;
        Place(rewardPickSubtitle.rectTransform, 0f, 480f, 868f, 92f);

        // 3 Reward Cards container
        var stack = new GameObject("RewardCards", typeof(RectTransform));
        stack.transform.SetParent(board.transform, false);
        Place(stack.GetComponent<RectTransform>(), 0f, -20f, 868f, 846f);
        rewardCardsContainer = stack;

        var vlg = stack.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 22f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        for (int i = 0; i < 3; i++)
            BuildRewardChoiceCard(stack.transform, i);

        // Belt-Full Sub-Panel (shown when picking an item with 3/3 belt)
        var beltSub = new GameObject("RewardBeltFullSubPanel", typeof(RectTransform));
        beltSub.transform.SetParent(board.transform, false);
        Place(beltSub.GetComponent<RectTransform>(), 0f, -20f, 868f, 846f);
        rewardBeltFullSubPanel = beltSub;

        var beltCard = MakePaperBox(beltSub.transform, PaperCard, PaperBorder, 20f, 6f, -8f);
        Stretch(beltCard.transform.parent.GetComponent<RectTransform>());

        var beltTitle = MakeText(beltCard.transform, "Sabuk penuh! Buang 1 item:", 36, EnemyHpText, true);
        Place(beltTitle.rectTransform, 0f, 326f, 780f, 68f);

        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            int slot = i;
            float yPos = 175f - i * 155f;
            var btn = MakePaperButton(beltCard.transform, "", 0f, yPos, 760f, 126f, PaperCardAlt, PaperBorder, PaperInk, 26, () => OnRewardBeltDiscardChosen(slot));
            var lbl = MakeText(btn.transform.Find("Face"), "", 25, PaperInk, true);
            Stretch(lbl.rectTransform, 18f);
            rewardBeltDiscardBtns[i] = btn;
            rewardBeltDiscardLabels[i] = lbl;
        }

        MakePaperButton(beltCard.transform, "Batal ambil", 0f, -310f, 520f, 102f, MenuBtnFill, PaperBorder, PaperInk, 34, OnRewardBeltReplaceCancel);
        beltSub.SetActive(false);

        var footerBox = MakePaperBox(board.transform, PaperCardAlt, PaperBorder, 16f, 4f, -6f);
        footerBox.raycastTarget = false;
        Place(footerBox.transform.parent.GetComponent<RectTransform>(), 0f, -536f, 868f, 66f);
        rewardPickFooter = MakeText(footerBox.transform, "", 26, PaperInkSoft, true);
        Stretch(rewardPickFooter.rectTransform, 12f);

        rewardPickPanel.SetActive(false);
    }

    void BuildRewardChoiceCard(Transform parent, int cardIdx)
    {
        var go = new GameObject("RewardCard_" + cardIdx, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(868f, 256f);
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 256f;
        le.minHeight = 240f;
        rewardCardRoots[cardIdx] = go;

        var shadow = MakeSlicedPaper(go.transform, paperCardFlatSprite, PaperShadowStrong, 20f);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(6f, -9f);
        sRt.offsetMax = new Vector2(6f, -9f);

        var face = MakeSlicedPaper(go.transform, paperCardSprite, PaperCard, 20f);
        face.name = "Face";
        Stretch(face.rectTransform);

        var btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = face;
        int captured = cardIdx;
        btn.onClick.AddListener(() => OnRewardCardChosen(captured));

        var press = go.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = new Vector2(6f, -9f);
        press.pressedFaceShift = new Vector2(3.5f, -5f);

        var h = face.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(22, 22, 16, 16);
        h.spacing = 20f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        // Left colored paper circle badge + initial letter
        var iconHolder = new GameObject("IconBadge", typeof(RectTransform));
        iconHolder.transform.SetParent(face.transform, false);
        var ihLe = iconHolder.AddComponent<LayoutElement>();
        ihLe.preferredWidth = 136f;
        ihLe.preferredHeight = 136f;

        var icSh = MakeImage(iconHolder.transform, circle, PaperShadow);
        icSh.raycastTarget = false;
        Place(icSh.rectTransform, 4f, -6f, 124f, 124f);

        var icBorder = MakeImage(iconHolder.transform, circle, PaperBorder);
        icBorder.raycastTarget = false;
        Place(icBorder.rectTransform, 0f, 0f, 124f, 124f);

        var icFill = MakeImage(iconHolder.transform, circle, GoldPaper);
        icFill.raycastTarget = false;
        Place(icFill.rectTransform, 0f, 0f, 112f, 112f);
        rewardCardIconBgs[cardIdx] = icFill;

        var icLetter = MakeText(icFill.transform, "B", 54, PaperCard, true);
        Stretch(icLetter.rectTransform);
        rewardCardIconLetters[cardIdx] = icLetter;

        // Middle text stack (Tag + Name + Description)
        var textCol = new GameObject("TextCol", typeof(RectTransform));
        textCol.transform.SetParent(face.transform, false);
        var tcLe = textCol.AddComponent<LayoutElement>();
        tcLe.flexibleWidth = 1f;
        tcLe.preferredHeight = 204f;

        var tv = textCol.AddComponent<VerticalLayoutGroup>();
        tv.spacing = 6f;
        tv.childAlignment = TextAnchor.MiddleLeft;
        tv.childControlWidth = true;
        tv.childControlHeight = true;
        tv.childForceExpandWidth = true;
        tv.childForceExpandHeight = false;

        var tagWrap = new GameObject("TagRow", typeof(RectTransform));
        tagWrap.transform.SetParent(textCol.transform, false);
        tagWrap.AddComponent<LayoutElement>().preferredHeight = 32f;
        var tagBg = MakeSlicedPaper(tagWrap.transform, paperBarSprite, BerkahTagBg, 10f);
        tagBg.raycastTarget = false;
        var tagRt = tagBg.rectTransform;
        tagRt.anchorMin = new Vector2(0f, 0.5f);
        tagRt.anchorMax = new Vector2(0f, 0.5f);
        tagRt.pivot = new Vector2(0f, 0.5f);
        tagRt.anchoredPosition = Vector2.zero;
        tagRt.sizeDelta = new Vector2(210f, 30f);
        rewardCardTagBgs[cardIdx] = tagBg;
        var tagTxt = MakeText(tagBg.transform, "BERKAH (run ini)", 19, PaperCard, true);
        Stretch(tagTxt.rectTransform, 4f);
        rewardCardTagTexts[cardIdx] = tagTxt;

        var titleTxt = MakeText(textCol.transform, "", 35, PaperInk, true);
        titleTxt.alignment = TextAnchor.MiddleLeft;
        titleTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
        rewardCardTitles[cardIdx] = titleTxt;

        var descTxt = MakeText(textCol.transform, "", 24, PaperInkSoft, false);
        descTxt.alignment = TextAnchor.MiddleLeft;
        descTxt.lineSpacing = 1.05f;
        descTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;
        rewardCardDescs[cardIdx] = descTxt;

        // Right paper CTA pill ("PILIH")
        var pill = MakePaperBox(face.transform, AttackBtnFill, AttackBtnBorder, 14f, 4f, -6f);
        pill.raycastTarget = false;
        var pillLe = pill.transform.parent.gameObject.AddComponent<LayoutElement>();
        pillLe.preferredWidth = 118f;
        pillLe.preferredHeight = 70f;
        var pillTxt = MakeText(pill.transform, "PILIH", 27, PaperCard, true);
        Stretch(pillTxt.rectTransform);
    }

    void BuildPusakaChoiceCard(Transform parent, int cardIdx)
    {
        var go = new GameObject("PusakaCard_" + cardIdx, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(868f, 250f);
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 250f;
        le.minHeight = 236f;
        pusakaCardRoots[cardIdx] = go;

        var shadow = MakeSlicedPaper(go.transform, paperCardFlatSprite, PaperShadowStrong, 20f);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(6f, -9f);
        sRt.offsetMax = new Vector2(6f, -9f);

        var face = MakeSlicedPaper(go.transform, paperCardSprite, PaperCard, 20f);
        face.name = "Face";
        Stretch(face.rectTransform);

        var btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = face;
        int captured = cardIdx;
        btn.onClick.AddListener(() => OnPusakaCardChosen(captured));

        var press = go.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = new Vector2(6f, -9f);
        press.pressedFaceShift = new Vector2(3.5f, -5f);

        var h = face.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(24, 24, 18, 18);
        h.spacing = 22f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        // Left cardstock medallion for icon
        var iconFrame = MakePaperBox(face.transform, PaperCardAlt, PaperBorder, 18f, 4f, -6f);
        iconFrame.raycastTarget = false;
        var ifLe = iconFrame.transform.parent.gameObject.AddComponent<LayoutElement>();
        ifLe.preferredWidth = 156f;
        ifLe.preferredHeight = 156f;

        var iconImg = MakeImage(iconFrame.transform, kerisIconSprite, Color.white);
        iconImg.raycastTarget = false;
        iconImg.preserveAspect = true;
        Place(iconImg.rectTransform, 0f, 0f, 118f, 118f);
        pusakaCardIcons[cardIdx] = iconImg;

        // Middle text stack (Name + Description)
        var textCol = new GameObject("TextCol", typeof(RectTransform));
        textCol.transform.SetParent(face.transform, false);
        var tcLe = textCol.AddComponent<LayoutElement>();
        tcLe.flexibleWidth = 1f;
        tcLe.preferredHeight = 186f;

        var tv = textCol.AddComponent<VerticalLayoutGroup>();
        tv.spacing = 8f;
        tv.childAlignment = TextAnchor.MiddleLeft;
        tv.childControlWidth = true;
        tv.childControlHeight = true;
        tv.childForceExpandWidth = true;
        tv.childForceExpandHeight = false;

        var titleTxt = MakeText(textCol.transform, "", 38, PaperInk, true);
        titleTxt.alignment = TextAnchor.MiddleLeft;
        titleTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
        pusakaCardTitles[cardIdx] = titleTxt;

        var descTxt = MakeText(textCol.transform, "", 27, PaperInkSoft, false);
        descTxt.alignment = TextAnchor.MiddleLeft;
        descTxt.lineSpacing = 1.08f;
        descTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;
        pusakaCardDescs[cardIdx] = descTxt;

        // Right paper CTA pill ("PILIH")
        var pill = MakePaperBox(face.transform, AttackBtnFill, AttackBtnBorder, 14f, 4f, -6f);
        pill.raycastTarget = false;
        var pillLe = pill.transform.parent.gameObject.AddComponent<LayoutElement>();
        pillLe.preferredWidth = 128f;
        pillLe.preferredHeight = 72f;
        var pillTxt = MakeText(pill.transform, "PILIH", 28, PaperCard, true);
        Stretch(pillTxt.rectTransform);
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
        MakePaperButton(card.transform, "Ulang Run", 0f, -65f, 520f, 112f, ShuffleBtnFill, ShuffleBtnBorder, PaperCard, 42, RestartActiveRun);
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
        Color blade = Hex(0xdde5ed), bladeLit = Hex(0xf4f7fa), hilt = Hex(0xe2ae45), guard = Hex(0xc44c34), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1), v = y / (float)(n - 1);
                float diag = u - v, sum = u + v;
                float wave = Mathf.Sin(sum * 16f) * 0.036f;
                float bladeDist = Mathf.Abs(diag - wave);
                float bladeHalf = Mathf.Lerp(0.088f, 0.018f, Mathf.Clamp01((sum - 0.50f) / 1.24f));
                Color c = Color.clear;
                if (sum >= 0.48f && sum <= 1.74f)
                {
                    if (bladeDist < bladeHalf) c = (diag - wave) < 0f ? bladeLit : blade;
                    else if (bladeDist < bladeHalf + 0.042f) c = edge;
                }
                // Cross-guard (ganja)
                float gDist = Mathf.Abs(sum - 0.50f);
                if (gDist < 0.055f && Mathf.Abs(diag) < 0.22f) c = guard;
                else if (gDist < 0.090f && Mathf.Abs(diag) < 0.25f && c.a < 0.5f) c = edge;

                // Carved golden hilt
                float hx = Mathf.Abs(u - 0.21f) + Mathf.Abs(v - 0.21f);
                if (hx < 0.125f) c = hilt;
                else if (hx < 0.168f) c = edge;
                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Cut-paper rolled lontar palm-leaf manuscript with red cord (Lontar Anti-Lowbat)
    static Sprite MakeLontarPaperIcon(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color leaf = Hex(0xebd8a7), leafLit = Hex(0xf7ebd0), leafShade = Hex(0xd4ba80), cord = Hex(0xc44c34), ink = Hex(0x7c5c3e), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1), v = y / (float)(n - 1);
                Color c = Color.clear;

                // Slight diagonal tilt for lively papercraft feel
                float ru = (u - 0.5f) * 0.94f + (v - 0.5f) * 0.34f + 0.5f;
                float rv = -(u - 0.5f) * 0.34f + (v - 0.5f) * 0.94f + 0.5f;

                // Main horizontal lontar strip (ru: 0.14..0.86, rv: 0.26..0.74)
                bool inLeaf = ru >= 0.14f && ru <= 0.86f && rv >= 0.28f && rv <= 0.72f;
                bool leafEdge = !inLeaf && ru >= 0.10f && ru <= 0.90f && rv >= 0.24f && rv <= 0.76f;

                // Rolled scroll ends left & right
                float lDist = Vector2.Distance(new Vector2(ru, rv), new Vector2(0.16f, 0.50f));
                float rDist = Vector2.Distance(new Vector2(ru, rv), new Vector2(0.84f, 0.50f));
                bool inRoll = lDist <= 0.16f || rDist <= 0.16f;
                bool rollEdge = !inRoll && (lDist <= 0.20f || rDist <= 0.20f);

                if (inLeaf)
                {
                    c = rv > 0.56f ? leafLit : (rv < 0.38f ? leafShade : leaf);
                    // Faux aksara script lines
                    bool scriptLine = ru > 0.28f && ru < 0.72f &&
                                      ((Mathf.Abs(rv - 0.58f) < 0.022f && Mathf.Sin(ru * 46f) > -0.25f) ||
                                       (Mathf.Abs(rv - 0.44f) < 0.022f && Mathf.Sin(ru * 38f + 1.4f) > -0.25f));
                    if (scriptLine) c = ink;
                }
                else if (leafEdge) c = edge;

                if (inRoll)
                {
                    c = (lDist < 0.065f || rDist < 0.065f) ? leafShade : leafLit;
                    if (Mathf.Abs(lDist - 0.09f) < 0.022f || Mathf.Abs(rDist - 0.09f) < 0.022f) c = edge;
                }
                else if (rollEdge && c.a < 0.5f) c = edge;

                // Red binding cord + small brass knot in the middle
                if (inLeaf && Mathf.Abs(ru - 0.50f) < 0.045f) c = cord;
                else if (inLeaf && Mathf.Abs(ru - 0.50f) < 0.072f) c = edge;
                float knotD = Vector2.Distance(new Vector2(ru, rv), new Vector2(0.50f, 0.50f));
                if (knotD < 0.075f) c = Hex(0xe5b449);
                else if (knotD < 0.105f) c = edge;

                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Cut-paper wooden spinning top with gold/red stripes (Gasing Turbo)
    static Sprite MakeGasingPaperIcon(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color wood = Hex(0xc98845), woodLit = Hex(0xe2a864), gold = Hex(0xf2c24f), red = Hex(0xc44c34), pin = Hex(0x8e7c6c), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1), v = y / (float)(n - 1);
                // Slight tilt for spinning energy
                float ru = (u - 0.5f) * 0.96f - (v - 0.5f) * 0.24f + 0.5f;
                float rv = (u - 0.5f) * 0.24f + (v - 0.5f) * 0.96f + 0.5f;

                Color c = Color.clear;

                // Top wooden stem (ru: 0.44..0.56, rv: 0.72..0.88)
                bool inStem = Mathf.Abs(ru - 0.5f) <= 0.055f && rv >= 0.72f && rv <= 0.88f;
                bool stemEdge = !inStem && Mathf.Abs(ru - 0.5f) <= 0.090f && rv >= 0.70f && rv <= 0.91f;

                // Lower metal tip (rv: 0.10..0.28)
                float pinHalf = Mathf.Lerp(0.015f, 0.075f, Mathf.Clamp01((rv - 0.10f) / 0.18f));
                bool inPin = rv >= 0.10f && rv <= 0.29f && Mathf.Abs(ru - 0.5f) <= pinHalf;
                bool pinEdge = !inPin && rv >= 0.07f && rv <= 0.30f && Mathf.Abs(ru - 0.5f) <= pinHalf + 0.036f;

                // Round pear-shaped top body (rv: 0.26..0.75)
                float bodyHalf = 0f;
                if (rv >= 0.26f && rv <= 0.75f)
                {
                    float t = (rv - 0.26f) / 0.49f; // 0 bottom -> 1 top
                    bodyHalf = Mathf.Sin(Mathf.Pow(t, 0.68f) * Mathf.PI) * 0.36f;
                }
                bool inBody = bodyHalf > 0.01f && Mathf.Abs(ru - 0.5f) <= bodyHalf;
                bool bodyEdge = !inBody && rv >= 0.22f && rv <= 0.79f && Mathf.Abs(ru - 0.5f) <= bodyHalf + 0.040f && bodyHalf > 0.001f;

                if (inPin) c = pin;
                else if (pinEdge) c = edge;

                if (inStem) c = ru < 0.5f ? woodLit : wood;
                else if (stemEdge && c.a < 0.5f) c = edge;

                if (inBody)
                {
                    if (rv > 0.53f && rv < 0.63f) c = red;
                    else if (rv > 0.44f && rv <= 0.53f) c = gold;
                    else c = ru < 0.48f ? woodLit : wood;
                }
                else if (bodyEdge && c.a < 0.5f) c = edge;

                // Two crisp motion arcs beside the top
                float dArcL = Mathf.Abs(Vector2.Distance(new Vector2(ru, rv), new Vector2(0.42f, 0.56f)) - 0.38f);
                if (ru < 0.18f && rv > 0.44f && rv < 0.68f && dArcL < 0.022f && c.a < 0.5f) c = edge;
                float dArcR = Mathf.Abs(Vector2.Distance(new Vector2(ru, rv), new Vector2(0.58f, 0.56f)) - 0.38f);
                if (ru > 0.82f && rv > 0.44f && rv < 0.68f && dArcR < 0.022f && c.a < 0.5f) c = edge;

                tex.SetPixel(x, y, c);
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

    // Cut-paper curved Banten machete with dark horn hilt & gold ferrule (Golok Ciomas)
    static Sprite MakeGolokPaperIcon(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color blade = Hex(0xd6dee6), bladeLit = Hex(0xf2f6fa), spine = Hex(0x9ea8b4), hilt = Hex(0x523624), ferrule = Hex(0xe2ae45), edge = PaperInk;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)(n - 1), v = y / (float)(n - 1);
                // Rotate coordinates -45 deg so golok runs diagonally from bottom-left (hilt) to top-right (tip)
                float s = (u + v) * 0.5f;   // 0..1 along blade length
                float d = (u - v) * 0.5f;   // perpendicular offset
                Color c = Color.clear;

                // Heavy curved golok blade (s: 0.34..0.88)
                if (s >= 0.32f && s <= 0.89f)
                {
                    float t = Mathf.Clamp01((s - 0.34f) / 0.54f);
                    float curve = -0.05f * Mathf.Sin(t * Mathf.PI);
                    float topEdge = curve + Mathf.Lerp(0.055f, 0.085f, t) * (1f - 0.85f * Mathf.Pow(Mathf.Max(0f, t - 0.72f) / 0.28f, 1.4f));
                    float botEdge = curve - Mathf.Lerp(0.055f, 0.095f, Mathf.Sin(t * Mathf.PI * 0.85f));
                    float distTop = topEdge - d;
                    float distBot = d - botEdge;
                    if (distTop >= 0f && distBot >= 0f && s >= 0.34f && s <= 0.87f)
                        c = distBot < 0.032f ? bladeLit : (distTop < 0.024f ? spine : blade);
                    else if (distTop >= -0.026f && distBot >= -0.026f)
                        c = edge;
                }

                // Golden ferrule collar (s: 0.29..0.36)
                if (s >= 0.29f && s <= 0.36f && Mathf.Abs(d) <= 0.068f)
                    c = ferrule;
                else if (s >= 0.27f && s <= 0.38f && Mathf.Abs(d) <= 0.088f && c.a < 0.5f)
                    c = edge;

                // Carved dark wood/horn hilt curving slightly down (s: 0.12..0.30)
                if (s >= 0.11f && s <= 0.31f)
                {
                    float ht = Mathf.Clamp01((0.30f - s) / 0.18f);
                    float hCurve = -0.045f * ht * ht;
                    float hDist = Mathf.Abs(d - hCurve);
                    if (hDist <= 0.054f && s >= 0.13f && s <= 0.29f) c = hilt;
                    else if (hDist <= 0.078f && c.a < 0.5f) c = edge;
                }

                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Thin dark-brown jagged crack lines overlay for Cracked tiles
    static Sprite MakePaperCrackSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color crack = new Color(0.28f, 0.16f, 0.09f, 0.88f);
        Color crackHi = new Color(0.98f, 0.94f, 0.86f, 0.45f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, Color.clear);

        void DrawSeg(Vector2 a, Vector2 b, float width)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * n * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                float t = steps > 0 ? i / (float)steps : 0f;
                Vector2 p = Vector2.Lerp(a, b, t) * (n - 1);
                int cx = Mathf.RoundToInt(p.x);
                int cy = Mathf.RoundToInt(p.y);
                int rad = Mathf.CeilToInt(width);
                for (int dy = -rad; dy <= rad; dy++)
                    for (int dx = -rad; dx <= rad; dx++)
                    {
                        int px = cx + dx, py = cy + dy;
                        if (px < 0 || px >= n || py < 0 || py >= n) continue;
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist <= width) tex.SetPixel(px, py, crack);
                        else if (dist <= width + 1.2f && dx > 0 && dy < 0 && tex.GetPixel(px, py).a < 0.1f)
                            tex.SetPixel(px, py, crackHi);
                    }
            }
        }

        // Main jagged crack from top-left to bottom-right + two branches
        DrawSeg(new Vector2(0.14f, 0.88f), new Vector2(0.36f, 0.64f), 1.5f);
        DrawSeg(new Vector2(0.36f, 0.64f), new Vector2(0.30f, 0.48f), 1.5f);
        DrawSeg(new Vector2(0.30f, 0.48f), new Vector2(0.58f, 0.34f), 1.4f);
        DrawSeg(new Vector2(0.58f, 0.34f), new Vector2(0.84f, 0.14f), 1.2f);
        DrawSeg(new Vector2(0.36f, 0.64f), new Vector2(0.66f, 0.72f), 1.1f);
        DrawSeg(new Vector2(0.58f, 0.34f), new Vector2(0.46f, 0.14f), 1.1f);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Charcoal oval paper mask with dull purple crack lines and 2 curved eye holes (Topeng Senyap placeholder)
    static Sprite MakeTopengSenyapSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color body = TopengCharcoal;
        Color bodyLit = Hex(0x3c3544);
        Color edge = Hex(0x1b1720);
        Color crackPurple = Hex(0x7c5a96);
        Color eyeGlow = Hex(0xd8b8f2);

        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x / (float)(n - 1)) * 2f - 1f; // -1..1
                float v = (y / (float)(n - 1)) * 2f - 1f; // -1..1

                // Slightly tapered oval mask (narrower chin at bottom)
                float taper = v < 0f ? 1f + 0.18f * (-v) : 1f;
                float rx = (u * taper) / 0.74f;
                float ry = v / 0.88f;
                float dist = Mathf.Sqrt(rx * rx + ry * ry);
                if (dist > 1.04f) { tex.SetPixel(x, y, Color.clear); continue; }

                // Two curved crescent eye holes
                bool inEyeL = Mathf.Abs(u + 0.28f) < 0.18f && Mathf.Abs(v - (0.14f + 0.12f * Mathf.Cos((u + 0.28f) * 8f))) < 0.085f;
                bool inEyeR = Mathf.Abs(u - 0.28f) < 0.18f && Mathf.Abs(v - (0.14f + 0.12f * Mathf.Cos((u - 0.28f) * 8f))) < 0.085f;
                if (inEyeL || inEyeR)
                {
                    tex.SetPixel(x, y, new Color(eyeGlow.r, eyeGlow.g, eyeGlow.b, 0.22f));
                    continue;
                }

                // Subtle crack lines in dull purple
                bool crack1 = v > -0.15f && v < 0.75f && Mathf.Abs(u - (0.04f * Mathf.Sin(v * 11f))) < 0.032f;
                bool crack2 = u > -0.55f && u < 0.05f && Mathf.Abs(v - (-0.28f + 0.35f * u)) < 0.028f;

                Color c = (u < -0.15f && v > 0.15f) ? bodyLit : body;
                if (dist > 0.94f) c = edge;
                else if (crack1 || crack2) c = crackPurple;

                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    // Cut-paper cream sword with warm brown cut border for 5-letter Tebas slash
    static Sprite MakePaperSwordSprite(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color blade = Hex(0xf8f1e2), bladeShade = Hex(0xe6d9c2), hilt = Hex(0x8a5a32), guard = GoldPaper, edge = PaperBorder;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = (y / (float)(h - 1)) * 2f - 1f; // -1..1
                Color c = Color.clear;

                // Hilt (u: 0.04..0.22)
                if (u >= 0.04f && u <= 0.22f && Mathf.Abs(v) <= 0.24f)
                    c = (u < 0.07f || Mathf.Abs(v) > 0.16f) ? edge : hilt;

                // Cross-guard (u: 0.20..0.28)
                if (u >= 0.20f && u <= 0.28f && Mathf.Abs(v) <= 0.68f)
                    c = (u < 0.22f || u > 0.26f || Mathf.Abs(v) > 0.56f) ? edge : guard;

                // Tapered paper blade (u: 0.28..0.96)
                if (u >= 0.28f && u <= 0.96f)
                {
                    float t = (u - 0.28f) / 0.68f;
                    float halfH = t < 0.78f ? 0.34f : Mathf.Lerp(0.34f, 0.02f, (t - 0.78f) / 0.22f);
                    float d = Mathf.Abs(v);
                    if (d <= halfH)
                    {
                        bool onEdge = d >= halfH - 0.09f || u >= 0.93f;
                        c = onEdge ? edge : (v > 0f ? blade : bladeShade);
                    }
                }
                tex.SetPixel(x, y, c);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }

    // Small cut cardstock rectangle (tintable for tornado, confetti, and black topeng shreds)
    static Sprite MakePaperScrapSprite(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color edge = new Color(0.38f, 0.24f, 0.14f, 1f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool inside = x >= 2 && x <= w - 3 && y >= 2 && y <= h - 3;
                bool border = x == 1 || x == w - 2 || y == 1 || y == h - 2;
                tex.SetPixel(x, y, inside ? Color.white : border ? edge : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }

    // 3 distinct broken charcoal shards with purple crack lines (topeng_robek_1..3 placeholder)
    static Sprite MakeTopengShardSprite(int n, int pieceIdx)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color body = TopengCharcoal;
        Color bodyLit = Hex(0x3c3544);
        Color edge = Hex(0x1b1720);
        Color crackPurple = Hex(0x8a5cc7);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x / (float)(n - 1)) * 2f - 1f;
                float v = (y / (float)(n - 1)) * 2f - 1f;
                float r = Mathf.Sqrt(u * u + v * v);
                float ang = Mathf.Atan2(v, u);
                float jagged = 0.72f + 0.14f * Mathf.Sin(ang * (3f + pieceIdx) + pieceIdx * 1.7f) + 0.08f * Mathf.Cos(ang * 5f);
                // Slice shape slightly differently per pieceIdx (0: left-top, 1: right-top, 2: bottom chin)
                bool cut = pieceIdx == 0 ? (u < 0.28f && v > -0.45f)
                         : pieceIdx == 1 ? (u > -0.28f && v > -0.45f)
                         : (v < 0.25f);
                if (!cut || r > jagged) { tex.SetPixel(x, y, Color.clear); continue; }
                bool onBorder = r > jagged - 0.10f || (pieceIdx == 0 && u > 0.19f) || (pieceIdx == 1 && u < -0.19f) || (pieceIdx == 2 && v > 0.16f);
                bool onCrack = Mathf.Abs(u * 0.7f - v * 0.6f + (pieceIdx - 1) * 0.18f) < 0.065f;
                tex.SetPixel(x, y, onBorder ? edge : onCrack ? crackPurple : (u < 0f ? bodyLit : body));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }
}
