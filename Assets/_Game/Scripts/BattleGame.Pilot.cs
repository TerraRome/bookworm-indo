using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class BantenMapData
{
    public float[] canvas;
    public BantenMapNode[] nodes;
    public BantenMapNode[] markers;
}

[System.Serializable]
public class BantenMapNode
{
    public string id;
    public string name;
    public int stage;
    public float[] px;
    public bool elite;
    public bool penjaga;
}

[System.Serializable]
public class IndonesiaMapData
{
    public float[] canvas;
    public IndonesiaRegion[] regions;
}

[System.Serializable]
public class IndonesiaRegion
{
    public string id;
    public string nama;
    public int provinsi;
    public float[] label;
}

// TASK-009: layar pilot Banten (komik bisu, peta Banten + peta Indonesia, Tas Pusaka, Kartu Provinsi, Album).
// Dibangun sekali di BuildUi dengan helper kertas yang sama dengan layar battle.
public partial class BattleGame
{
    const int ScreenKomik = 4, ScreenTas = 5, ScreenAlbum = 6, ScreenKartu = 7, ScreenEnding = 8, ScreenPetaBanten = 9;
    const int KomikPanelCount = 6;
    const int TasPocketCount = 8;
    const int AlbumMaxSlots = 10;
    const float MapZoom = 1.15f;

    static readonly Color NodeCream = Hex(0xf4ecdc);
    static readonly Color NodeElite = Hex(0x8a5cc7);
    static readonly Color NodePenjaga = Hex(0xc4473a);
    static readonly Color NodeLocked = Hex(0xb9b0a0);
    static readonly Color RegionGrey = Hex(0xcbc6b6);
    static readonly Color SilhouetteInk = new Color(0.29f, 0.16f, 0.07f, 0.30f);

    // Pocket centres on tas_pusaka.png (1024 px, origin = image centre, y up)
    static readonly Vector2[] TasPocketPx =
    {
        new Vector2(-194f, 72f), new Vector2(150f, 72f),
        new Vector2(-222f, -113f), new Vector2(-24f, -113f), new Vector2(175f, -113f),
        new Vector2(-222f, -253f), new Vector2(-24f, -253f), new Vector2(175f, -253f),
    };

    GameObject komikPanel, petaPanel, indoOverlay, tasPanel, albumPanel, kartuPanel, endingPanel;
    Text pilotToastText;
    GameObject pilotToastGo;
    float pilotToastUntil;

    // Komik
    Image komikImage;
    readonly Image[] komikDots = new Image[KomikPanelCount];
    int komikIndex;
    System.Action komikDone;

    // Ending (komik akhir + topeng + huruf)
    Image endingImage, endingGlow;
    RectTransform endingFxLayer;
    GameObject endingNextBtn;
    readonly Image[] endingShards = new Image[6];
    readonly RectTransform[] endingLetters = new RectTransform[6];
    readonly CanvasGroup[] endingLetterAlpha = new CanvasGroup[6];
    Sprite checkSprite;
    bool endingSkip;

    // Peta Banten
    BantenMapData bantenMap;
    RectTransform mapSheet, jekAnchor;
    PaperPuppet mapJek;
    readonly Image[] nodeFills = new Image[6];
    readonly Image[] nodeRings = new Image[6];
    readonly Text[] nodeNums = new Text[6];
    readonly Image[] nodeChecks = new Image[6];
    readonly Image[] nodeLocks = new Image[6];
    readonly Vector2[] nodeAnchors = new Vector2[6];
    Text mapHint, mapHpText;
    GameObject mapTasBtn;
    readonly Image[] mapPusakaIcons = new Image[Battle.MaxPusaka];
    readonly Image[] mapSabukIcons = new Image[SaveData.MaxSabuk];

    // Tas Pusaka
    readonly Image[] tasPocketIcons = new Image[TasPocketCount];
    readonly Text[] tasPocketMarks = new Text[TasPocketCount];
    readonly GameObject[] tasPocketChecks = new GameObject[TasPocketCount];
    readonly string[] tasPocketIds = new string[TasPocketCount];
    readonly Image[] tasLoadoutIcons = new Image[Battle.MaxPusaka];
    readonly Text[] tasLoadoutNames = new Text[Battle.MaxPusaka];
    readonly Image[] tasSabukIcons = new Image[SaveData.MaxSabuk];
    readonly Text[] tasSabukNames = new Text[SaveData.MaxSabuk];
    readonly GameObject[] tasBuangBtns = new GameObject[SaveData.MaxSabuk];
    readonly Text[] tasBuangLabels = new Text[SaveData.MaxSabuk];
    int tasBuangArmed = -1;
    Text tasInfoText;
    GameObject tasDepartBtn;
    System.Action tasDepart;

    // Kartu + Album
    Text kartuTitle, kartuSub, kartuNewBanner, kartuHewan, kartuLegenda, kartuPusaka, kartuKata, kartuRumahCaption, kartuIbukota;
    Image kartuRumah, kartuPusakaIcon;
    RawImage kartuMiniMap;
    Text kartuBackLabel;
    System.Action kartuBack, albumBack;
    int albumPage;
    Text albumPageTitle, albumProgress;
    readonly GameObject[] albumSlots = new GameObject[AlbumMaxSlots];
    readonly Image[] albumSlotFaces = new Image[AlbumMaxSlots];
    readonly Image[] albumSlotPics = new Image[AlbumMaxSlots];
    readonly Text[] albumSlotNames = new Text[AlbumMaxSlots];
    readonly Text[] albumSlotMarks = new Text[AlbumMaxSlots];
    readonly string[] albumSlotIds = new string[AlbumMaxSlots];
    readonly Image[] albumDots = new Image[7];

    static Sprite BantenArt(string name) => Resources.Load<Sprite>("Banten/" + name);

    Sprite ItemIcon(ItemId id) => id switch
    {
        ItemId.JamuSehat => BantenArt("jamu_sehat"),
        ItemId.DaunSirih => BantenArt("daun_sirih"),
        ItemId.SambalPedas => BantenArt("sambal_pedas"),
        _ => square
    };

    bool RunInProgress => run != null && !run.Battle.Won && !run.Battle.Lost;

    // ------------------------------------------------------------------------
    // FLOW
    // ------------------------------------------------------------------------

    public void OnMainPressed()
    {
        if (save == null) save = SaveStore.Load();
        if (!save.komikPembuka) ShowKomik(() => { save.komikPembuka = true; SaveCurrentProgress(); ShowBantenMap(); });
        else ShowBantenMap();
    }

    void HidePilotPanels()
    {
        if (komikPanel == null) return;
        komikPanel.SetActive(false);
        petaPanel.SetActive(false);
        indoOverlay.SetActive(false);
        tasPanel.SetActive(false);
        albumPanel.SetActive(false);
        kartuPanel.SetActive(false);
        endingPanel.SetActive(false);
        pilotToastGo.SetActive(false);
    }

    void EnterPilotScreen(int state, GameObject panel)
    {
        StopAllCoroutines();
        RestoreTimeScale();
        ClearFxPool();
        busy = false;
        screenState = state;
        titlePanel.SetActive(false);
        battlePanel.SetActive(false);
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);
        pusakaPickPanel.SetActive(false);
        if (rewardPickPanel != null) rewardPickPanel.SetActive(false);
        if (mapScreen != null) mapScreen.Hide();
        HidePusakaTooltip();
        HidePilotPanels();
        panel.SetActive(true);
    }

    void ResumeBattleFromMap()
    {
        EnterBattleScreen(false);
        StartCoroutine(SlideInEnemy());
        SyncEnemyTelegraphPose();
    }

    // Android Back for pilot screens. True = handled.
    bool HandlePilotBack()
    {
        switch (screenState)
        {
            case ScreenKomik: FinishKomik(); return true;
            case ScreenEnding: endingSkip = true; if (endingNextBtn.activeSelf) ShowBantenKartuAfterWin(); return true;
            case ScreenTas: ShowBantenMap(); return true;
            case ScreenAlbum: albumBack?.Invoke(); return true;
            case ScreenKartu: kartuBack?.Invoke(); return true;
            case ScreenPetaBanten:
                if (indoOverlay.activeSelf) indoOverlay.SetActive(false);
                else ShowTitle();
                return true;
        }
        return false;
    }

    void ShowPilotToast(string msg)
    {
        pilotToastText.text = msg;
        pilotToastGo.SetActive(true);
        pilotToastGo.transform.SetAsLastSibling();
        pilotToastUntil = Time.unscaledTime + 1.8f;
    }

    void UpdatePilotToast()
    {
        if (pilotToastGo != null && pilotToastGo.activeSelf && Time.unscaledTime > pilotToastUntil)
            pilotToastGo.SetActive(false);
    }

    // ------------------------------------------------------------------------
    // KOMIK BISU
    // ------------------------------------------------------------------------

    public void ShowKomik(System.Action onDone)
    {
        EnterPilotScreen(ScreenKomik, komikPanel);
        komikDone = onDone;
        SetKomikPanel(0);
    }

    void SetKomikPanel(int idx)
    {
        komikIndex = Mathf.Clamp(idx, 0, KomikPanelCount - 1);
        komikImage.sprite = BantenArt("komik_banten_" + (komikIndex + 1));
        for (int i = 0; i < KomikPanelCount; i++)
            komikDots[i].color = i == komikIndex ? GoldPaper : new Color(1f, 1f, 1f, 0.35f);
        StartCoroutine(Pop(komikImage.transform, 1.03f));
    }

    public void KomikStep(int dir)
    {
        if (screenState != ScreenKomik) return;
        if (dir > 0 && komikIndex >= KomikPanelCount - 1) { FinishKomik(); return; }
        if (dir < 0 && komikIndex == 0) return;
        SetKomikPanel(komikIndex + dir);
    }

    void FinishKomik()
    {
        komikImage.sprite = null;
        var cb = komikDone;
        komikDone = null;
        Resources.UnloadUnusedAssets();
        if (cb != null) cb();
        else ShowTitle();
    }

    void BuildKomikPanel()
    {
        komikPanel = new GameObject("KomikPanel", typeof(RectTransform));
        komikPanel.transform.SetParent(safeRoot, false);
        Stretch(komikPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(komikPanel.transform, "KomikNight", NightBgPaper);

        var frameSh = MakeImage(komikPanel.transform, square, PaperShadowStrong);
        Place(frameSh.rectTransform, 10f, 26f, 1000f, 1250f);
        komikImage = MakeImage(komikPanel.transform, null, Color.white);
        komikImage.preserveAspect = true;
        komikImage.raycastTarget = false;
        Place(komikImage.rectTransform, 0f, 40f, 1000f, 1250f);

        var input = MakeImage(komikPanel.transform, square, Color.clear);
        Stretch(input.rectTransform);
        input.gameObject.AddComponent<PilotSwipe>().onStep = KomikStep;

        for (int i = 0; i < KomikPanelCount; i++)
        {
            komikDots[i] = MakeImage(komikPanel.transform, circle, Color.white);
            komikDots[i].raycastTarget = false;
            Place(komikDots[i].rectTransform, (i - (KomikPanelCount - 1) * 0.5f) * 44f, -660f, 24f, 24f);
        }
        var hint = MakeText(komikPanel.transform, "Ketuk atau geser untuk lanjut", 30, NightSubCream, false);
        Place(hint.rectTransform, 0f, -720f, 800f, 50f);

        var skip = MakePaperButton(komikPanel.transform, "Lewati", 0f, 0f, 200f, 84f, MenuBtnFill, PaperBorder, PaperInk, 34, FinishKomik);
        AnchorTo(skip.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-130f, -70f));
        komikPanel.SetActive(false);
    }

    // ------------------------------------------------------------------------
    // BANTEN BEBAS: topeng beterbangan -> komik akhir (huruf kembali) -> Kartu
    // ------------------------------------------------------------------------

    void ShowBantenEnding()
    {
        EnterPilotScreen(ScreenEnding, endingPanel);
        endingSkip = false;
        StartCoroutine(EndingRoutine());
    }

    IEnumerator EndingRoutine()
    {
        endingNextBtn.SetActive(false);
        endingImage.sprite = BantenArt("komik_akhir_banten");
        endingImage.color = new Color(1f, 1f, 1f, 0f);
        endingGlow.color = new Color(1f, 0.93f, 0.6f, 0f);
        for (int i = 0; i < endingLetters.Length; i++) endingLetters[i].gameObject.SetActive(false);

        // 1) Potongan Topeng Senyap meledak keluar lalu jatuh
        var vel = new Vector2[endingShards.Length];
        for (int i = 0; i < endingShards.Length; i++)
        {
            float a = (i / (float)endingShards.Length) * Mathf.PI * 2f + 0.4f;
            vel[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.8f + 0.9f) * 900f;
            endingShards[i].gameObject.SetActive(true);
            endingShards[i].rectTransform.anchoredPosition = new Vector2(0f, 80f);
            endingShards[i].color = Color.white;
        }
        for (float t = 0f; t < 1.3f && !endingSkip; t += Time.deltaTime)
        {
            for (int i = 0; i < endingShards.Length; i++)
            {
                var rt = endingShards[i].rectTransform;
                vel[i].y -= 1900f * Time.deltaTime;
                rt.anchoredPosition += vel[i] * Time.deltaTime;
                rt.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 1f : -1f) * t * 380f);
                endingShards[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(1.6f - t * 1.2f));
            }
            endingImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01((t - 0.5f) * 1.6f));
            yield return null;
        }
        for (int i = 0; i < endingShards.Length; i++) endingShards[i].gameObject.SetActive(false);
        endingImage.color = Color.white;

        // 2) Huruf terbang kembali masuk ke balon kata
        var target = new Vector2(0f, 435f);
        for (int i = 0; i < endingLetters.Length && !endingSkip; i++)
        {
            var rt = endingLetters[i];
            rt.gameObject.SetActive(true);
            Vector2 from = new Vector2((i - 2.5f) * 150f, -820f);
            Vector2 to = target + new Vector2((i - 2.5f) * 70f, (i % 2 == 0 ? 18f : -18f));
            for (float t = 0f; t < 0.55f && !endingSkip; t += Time.deltaTime)
            {
                float k = t / 0.55f;
                float e = 1f - (1f - k) * (1f - k);
                rt.anchoredPosition = Vector2.Lerp(from, to, e) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 160f);
                rt.localScale = Vector3.one * Mathf.Lerp(1.2f, 0.6f, e);
                rt.localRotation = Quaternion.Euler(0f, 0f, (1f - e) * 160f);
                endingLetterAlpha[i].alpha = 1f - Mathf.Clamp01((k - 0.8f) * 5f);
                yield return null;
            }
            rt.gameObject.SetActive(false);
            endingGlow.color = new Color(1f, 0.93f, 0.6f, 0.12f + 0.05f * i);
        }
        for (int i = 0; i < endingLetters.Length; i++) endingLetters[i].gameObject.SetActive(false);
        endingGlow.color = new Color(1f, 0.93f, 0.6f, 0.3f);
        endingImage.color = Color.white;
        endingNextBtn.SetActive(true);
        StartCoroutine(Pop(endingNextBtn.transform, 1.1f));
    }

    void ShowBantenKartuAfterWin()
    {
        endingImage.sprite = null;
        Resources.UnloadUnusedAssets();
        ShowKartu(true, () => ShowBantenMap());
    }

    void BuildEndingPanel()
    {
        endingPanel = new GameObject("EndingPanel", typeof(RectTransform));
        endingPanel.transform.SetParent(safeRoot, false);
        Stretch(endingPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(endingPanel.transform, "EndingNight", NightBgPaper);

        endingImage = MakeImage(endingPanel.transform, null, Color.white);
        endingImage.preserveAspect = true;
        Place(endingImage.rectTransform, 0f, 60f, 1000f, 1250f);
        endingImage.gameObject.AddComponent<PilotSwipe>().onStep = _ => endingSkip = true;

        endingGlow = MakeImage(endingPanel.transform, circle, Color.clear);
        endingGlow.raycastTarget = false;
        Place(endingGlow.rectTransform, 0f, 435f, 640f, 300f);

        endingFxLayer = new GameObject("EndingFx", typeof(RectTransform)).GetComponent<RectTransform>();
        endingFxLayer.SetParent(endingPanel.transform, false);
        Stretch(endingFxLayer);

        for (int i = 0; i < endingShards.Length; i++)
        {
            endingShards[i] = MakeImage(endingFxLayer, BantenArt("topeng_robek_" + (i % 3 + 1)) ?? topengShardSprites[i % 3], Color.white);
            endingShards[i].raycastTarget = false;
            endingShards[i].preserveAspect = true;
            Place(endingShards[i].rectTransform, 0f, 0f, 220f, 220f);
            endingShards[i].gameObject.SetActive(false);
        }
        string word = "BANTEN";
        for (int i = 0; i < endingLetters.Length; i++)
        {
            var tile = MakePaperBox(endingFxLayer, PaperTile, PaperBorder, 14f, 4f, -5f);
            var wrap = tile.transform.parent.GetComponent<RectTransform>();
            Place(wrap, 0f, 0f, 96f, 96f);
            var t = MakeText(tile.transform, word[i].ToString(), 58, PaperInk, true);
            Stretch(t.rectTransform);
            tile.raycastTarget = false;
            endingLetters[i] = wrap;
            endingLetterAlpha[i] = wrap.gameObject.AddComponent<CanvasGroup>();
            endingLetterAlpha[i].blocksRaycasts = false;
            wrap.gameObject.SetActive(false);
        }

        endingNextBtn = MakePaperButton(endingPanel.transform, "Lanjut", 0f, -760f, 520f, 120f, AttackBtnFill, AttackBtnBorder, Color.white, 48, ShowBantenKartuAfterWin).gameObject;
        endingPanel.SetActive(false);
    }

    // ------------------------------------------------------------------------
    // PETA BANTEN (6 node) + PETA INDONESIA (7 region)
    // ------------------------------------------------------------------------

    public void ShowBantenMap(int hopFromStage = 0)
    {
        EnterPilotScreen(ScreenPetaBanten, petaPanel);
        if (save == null) save = SaveStore.Load();

        bool active = RunInProgress;
        int freed = active ? battle.EnemyIndex : 0;
        bool bebas = save.provinsiBebas.Contains("banten");
        int activeStage = 0;
        for (int i = 0; i < 6; i++)
        {
            int stage = i + 1;
            var st = Nusantara.StageState(stage, freed, bebas, active);
            if (st == NodeState.Active) activeStage = stage;
            var n = bantenMap.nodes[i];
            Color baseCol = n.penjaga ? NodePenjaga : n.elite ? NodeElite : NodeCream;
            nodeFills[i].color = st == NodeState.Done ? GoldPaper : st == NodeState.Locked ? Color.Lerp(baseCol, NodeLocked, 0.55f) : baseCol;
            nodeNums[i].gameObject.SetActive(st != NodeState.Done);
            nodeNums[i].color = (n.elite || n.penjaga) && st != NodeState.Locked ? NightTextCream : PaperInk;
            nodeChecks[i].gameObject.SetActive(st == NodeState.Done);
            nodeLocks[i].gameObject.SetActive(st == NodeState.Locked);
            nodeRings[i].gameObject.SetActive(st == NodeState.Active);
        }
        if (bebas && !active) activeStage = 1;

        if (bebas && !active) mapHint.text = "Banten bebas! Ketuk Ujung Kulon untuk main lagi.";
        else if (!active) mapHint.text = "Ketuk Ujung Kulon untuk berangkat.";
        else mapHint.text = $"Ketuk {bantenMap.nodes[activeStage - 1].name} untuk lanjut ({freed}/6 bebas).";

        // HUD: HP, 3 pusaka dibawa, sabuk
        var lo = active ? battle.Pusaka : save.Loadout();
        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            bool has = i < lo.Count;
            mapPusakaIcons[i].gameObject.SetActive(has);
            if (has) mapPusakaIcons[i].sprite = PusakaIcon(lo[i]);
        }
        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            bool has = i < save.sabuk.Count && System.Enum.TryParse<ItemId>(save.sabuk[i], out _);
            mapSabukIcons[i].gameObject.SetActive(has);
            if (has) mapSabukIcons[i].sprite = ItemIcon(System.Enum.Parse<ItemId>(save.sabuk[i]));
        }
        int hp = active ? battle.PlayerHp : Battle.BasePlayerMaxHp;
        int maxHp = active ? battle.PlayerMaxHp : Battle.BasePlayerMaxHp;
        mapHpText.text = $"JEK\n{hp}/{maxHp}";
        mapTasBtn.SetActive(!active);

        if (mapJek != null) mapJek.ResetToStandby();
        int from = hopFromStage >= 1 && hopFromStage < activeStage ? hopFromStage : activeStage;
        PlaceJek(from - 1, 0f);
        if (from != activeStage) StartCoroutine(JekHop(from - 1, activeStage - 1));
        StartCoroutine(PulseActiveNode());
    }

    void PlaceJek(int nodeIdx, float lift)
    {
        if (jekAnchor == null || nodeIdx < 0) return;
        jekAnchor.anchorMin = jekAnchor.anchorMax = nodeAnchors[nodeIdx];
        jekAnchor.anchoredPosition = new Vector2(JekSide(nodeIdx), -40f + lift);
    }

    // Jek berdiri di kiri node, kecuali node dekat tepi kiri layar
    float JekSide(int nodeIdx) => nodeAnchors[nodeIdx].x < 0.18f ? 84f : -84f;

    IEnumerator JekHop(int fromIdx, int toIdx)
    {
        yield return new WaitForSeconds(0.35f);
        for (float t = 0f; t < 0.8f; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / 0.8f);
            jekAnchor.anchorMin = jekAnchor.anchorMax = Vector2.Lerp(nodeAnchors[fromIdx], nodeAnchors[toIdx], k);
            jekAnchor.anchoredPosition = new Vector2(Mathf.Lerp(JekSide(fromIdx), JekSide(toIdx), k), -40f + Mathf.Sin(k * Mathf.PI) * 120f);
            yield return null;
        }
        PlaceJek(toIdx, 0f);
        if (mapJek != null) mapJek.Special(false);
    }

    IEnumerator PulseActiveNode()
    {
        while (true)
        {
            float s = 1f + 0.12f * Mathf.Sin(Time.time * 4f);
            for (int i = 0; i < 6; i++)
                if (nodeRings[i].gameObject.activeSelf) nodeRings[i].rectTransform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
    }

    void OnBantenNodeTap(int stage)
    {
        bool active = RunInProgress;
        var st = Nusantara.StageState(stage, active ? battle.EnemyIndex : 0, save.provinsiBebas.Contains("banten"), active);
        if (!active && stage == 1) { ShowTas(StartBantenRun); return; }
        if (st == NodeState.Active) { ResumeBattleFromMap(); return; }
        ShowPilotToast(st == NodeState.Done ? "Hewan di sini sudah bebas!" : "Bebaskan tempat sebelumnya dulu.");
    }

    void BuildBantenMapPanel()
    {
        petaPanel = new GameObject("PetaBantenPanel", typeof(RectTransform), typeof(RectMask2D));
        petaPanel.transform.SetParent(safeRoot, false);
        Stretch(petaPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(petaPanel.transform, "PetaSea", Hex(0x7db6c4));

        var dataAsset = Resources.Load<TextAsset>("Banten/peta_banten_data");
        bantenMap = dataAsset != null ? JsonUtility.FromJson<BantenMapData>(dataAsset.text) : null;
        if (bantenMap == null || bantenMap.nodes == null || bantenMap.nodes.Length < 6)
        {
            Debug.LogError("Resources/Banten/peta_banten_data.json tidak ada (jalankan menu Impor Art Banten).");
            bantenMap = new BantenMapData { canvas = new[] { 1080f, 1920f }, nodes = new BantenMapNode[6], markers = new BantenMapNode[0] };
            for (int i = 0; i < 6; i++) bantenMap.nodes[i] = new BantenMapNode { name = "Stage " + (i + 1), stage = i + 1, px = new[] { 200f + i * 90f, 1000f - i * 60f } };
        }
        float cw = bantenMap.canvas[0], ch = bantenMap.canvas[1];
        if (checkSprite == null) checkSprite = MapScreen.MakeCheckPaperSprite(64);

        var sheetImg = MakeImage(petaPanel.transform, BantenArt("peta_banten"), Color.white);
        sheetImg.raycastTarget = false;
        mapSheet = sheetImg.rectTransform;
        mapSheet.anchorMin = mapSheet.anchorMax = new Vector2(0.5f, 0.5f);
        mapSheet.pivot = new Vector2(0.5f, 1f - 900f / ch); // zoom ke daratan Banten
        var fit = sheetImg.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = cw / ch;
        mapSheet.localScale = Vector3.one * MapZoom;

        // Penanda provinsi: pita "Banten" di bawah Rumah Sulah Nyanda (rumah sudah tergambar di lembar peta)
        if (bantenMap.markers != null && bantenMap.markers.Length > 0 && bantenMap.markers[0].px != null)
        {
            var m = bantenMap.markers[0].px;
            var tag = BuildPaperRibbon(mapSheet, 0f, 0f, 170f, 52f, PaperCard, RibbonTailRed);
            tag.root.anchorMin = tag.root.anchorMax = new Vector2(m[0] / cw, 1f - (m[1] + 84f) / ch);
            tag.root.anchoredPosition = Vector2.zero;
            tag.root.localScale = Vector3.one / MapZoom;
            var tt = MakeText(tag.body.transform, "Banten", 30, PaperInk, true);
            Stretch(tt.rectTransform);
        }

        for (int i = 0; i < 6; i++)
        {
            var n = bantenMap.nodes[i];
            nodeAnchors[i] = new Vector2(n.px[0] / cw, 1f - n.px[1] / ch);
            var root = new GameObject("Node_" + (i + 1), typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(mapSheet, false);
            root.anchorMin = root.anchorMax = nodeAnchors[i];
            root.sizeDelta = new Vector2(92f, 92f);
            root.localScale = Vector3.one / MapZoom;

            nodeRings[i] = MakeImage(root, circle, new Color(1f, 0.9f, 0.45f, 0.55f));
            nodeRings[i].raycastTarget = false;
            Place(nodeRings[i].rectTransform, 0f, 0f, 132f, 132f);
            var sh = MakeImage(root, circle, PaperShadowStrong);
            sh.raycastTarget = false;
            Place(sh.rectTransform, 5f, -7f, 92f, 92f);
            var edge = MakeImage(root, circle, PaperBorder);
            Place(edge.rectTransform, 0f, 0f, 92f, 92f);
            nodeFills[i] = MakeImage(root, circle, NodeCream);
            nodeFills[i].raycastTarget = false;
            Place(nodeFills[i].rectTransform, 0f, 0f, 82f, 82f);
            nodeNums[i] = MakeText(root, (i + 1).ToString(), 46, PaperInk, true);
            Place(nodeNums[i].rectTransform, 0f, 2f, 92f, 92f);
            nodeChecks[i] = MakeImage(root, checkSprite, Color.white);
            nodeChecks[i].preserveAspect = true;
            Place(nodeChecks[i].rectTransform, 0f, 0f, 56f, 56f);
            nodeChecks[i].raycastTarget = false;
            nodeLocks[i] = MakeImage(root, padlockIconSprite, Color.white);
            nodeLocks[i].raycastTarget = false;
            Place(nodeLocks[i].rectTransform, 32f, -30f, 40f, 40f);

            if (n.penjaga)
            {
                var macan = MakeImage(root, BantenArt("macan_01_standby"), Color.white);
                macan.preserveAspect = true;
                macan.raycastTarget = false;
                Place(macan.rectTransform, 62f, 44f, 96f, 96f);
            }

            int stage = i + 1;
            var btn = edge.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => OnBantenNodeTap(stage));

            string label = n.name + (n.penjaga ? " · PENJAGA" : n.elite ? " · ELITE" : "");
            var pill = MakePaperBox(root, n.penjaga ? Hex(0xf2d4cc) : n.elite ? Hex(0xe3d4f2) : PaperCard, PaperBorder, 10f, 3f, -4f);
            pill.raycastTarget = false;
            var pillRt = pill.transform.parent.GetComponent<RectTransform>();
            float pw = label.Length * 14f + 34f;
            // label: kanan untuk node yang berdekatan (4, 5), atas/bawah untuk lainnya
            if (n.stage == 4 || n.stage == 5) Place(pillRt, 56f + pw * 0.5f, 0f, pw, 48f);
            else Place(pillRt, 0f, n.stage == 1 ? -76f : 78f, pw, 48f);
            var lt = MakeText(pill.transform, label, 26, PaperInk, true);
            Stretch(lt.rectTransform);
        }

        // Jek berdiri di node aktif
        jekAnchor = new GameObject("JekAnchor", typeof(RectTransform)).GetComponent<RectTransform>();
        jekAnchor.SetParent(mapSheet, false);
        jekAnchor.sizeDelta = new Vector2(10f, 10f);
        jekAnchor.localScale = Vector3.one / MapZoom;
        mapJek = InstantiatePaperPuppet(heroPaperPrefab, jekAnchor, 0.42f);

        // Atas: Judul | pita Banten | Album, Indonesia, Tas
        var ribbon = BuildPaperRibbon(petaPanel.transform, 0f, 0f, 420f, 104f, PaperCard, RibbonTailRed);
        AnchorTo(ribbon.root, new Vector2(0.5f, 1f), new Vector2(0f, -86f));
        var rt = MakeText(ribbon.body.transform, "Banten", 54, PaperInk, true);
        Stretch(rt.rectTransform);
        var sub = MakeText(petaPanel.transform, "Region Jawa · 6 tempat", 28, PaperInk, true);
        AnchorTo(sub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -170f));
        sub.rectTransform.sizeDelta = new Vector2(500f, 44f);

        AnchorTo(MakePaperButton(petaPanel.transform, "Judul", 0f, 0f, 180f, 84f, MenuBtnFill, PaperBorder, PaperInk, 32, ShowTitle).GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(115f, -70f));
        AnchorTo(MakePaperButton(petaPanel.transform, "Album", 0f, 0f, 180f, 84f, GoldPaper, PaperBorder, PaperInk, 32, () => ShowAlbum(() => ShowBantenMap())).GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-115f, -70f));
        AnchorTo(MakePaperButton(petaPanel.transform, "Indonesia", 0f, 0f, 220f, 84f, Hex(0x8ec3cf), PaperBorder, PaperInk, 32, ShowIndonesia).GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-135f, -175f));
        var tasBtn = MakePaperButton(petaPanel.transform, "Tas", 0f, 0f, 180f, 84f, Hex(0xc98a5a), PaperBorder, PaperCard, 34, () => ShowTas(null));
        AnchorTo(tasBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(115f, -175f));
        mapTasBtn = tasBtn.gameObject;

        // Bawah: petunjuk + HUD (HP, 3 pusaka, sabuk 3 item)
        var hintBox = MakePaperBox(petaPanel.transform, PaperCard, PaperBorder, 14f, 4f, -6f);
        hintBox.raycastTarget = false;
        AnchorTo(hintBox.transform.parent.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 262f));
        hintBox.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(940f, 70f);
        mapHint = MakeText(hintBox.transform, "", 30, PaperInk, true);
        Stretch(mapHint.rectTransform, 8f);

        var hud = MakePaperBox(petaPanel.transform, PaperCardAlt, PaperBorder, 18f, 5f, -7f);
        var hudRt = hud.transform.parent.GetComponent<RectTransform>();
        AnchorTo(hudRt, new Vector2(0.5f, 0f), new Vector2(0f, 120f));
        hudRt.sizeDelta = new Vector2(1040f, 180f);
        mapHpText = MakeText(hud.transform, "", 34, HeroHpText, true);
        Place(mapHpText.rectTransform, -420f, 0f, 180f, 150f);
        var pl = MakeText(hud.transform, "Pusaka dibawa", 24, PaperInkSoft, true);
        Place(pl.rectTransform, -105f, 62f, 340f, 36f);
        var sl = MakeText(hud.transform, "Sabuk item", 24, PaperInkSoft, true);
        Place(sl.rectTransform, 320f, 62f, 340f, 36f);
        for (int i = 0; i < Battle.MaxPusaka; i++)
            mapPusakaIcons[i] = MakeHudSlot(hud.transform, -215f + i * 110f, () => { if (!RunInProgress) ShowTas(null); });
        for (int i = 0; i < SaveData.MaxSabuk; i++)
            mapSabukIcons[i] = MakeHudSlot(hud.transform, 210f + i * 110f, () => { if (!RunInProgress) ShowTas(null); });

        BuildIndonesiaOverlay();
        petaPanel.SetActive(false);
    }

    Image MakeHudSlot(Transform parent, float x, UnityEngine.Events.UnityAction onTap)
    {
        var slot = MakePaperBox(parent, PaperCard, PaperBorder, 12f, 3f, -4f);
        Place(slot.transform.parent.GetComponent<RectTransform>(), x, -18f, 96f, 96f);
        var b = slot.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.onClick.AddListener(onTap);
        var dash = MakeImage(slot.transform, dashedSlotSprite, new Color(1f, 1f, 1f, 0.5f));
        dash.raycastTarget = false;
        Stretch(dash.rectTransform, 8f);
        var icon = MakeImage(slot.transform, null, Color.white);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        Stretch(icon.rectTransform, 6f);
        return icon;
    }

    public void ShowIndonesia()
    {
        indoOverlay.SetActive(true);
        indoOverlay.transform.SetAsLastSibling();
        StartCoroutine(Pop(indoOverlay.transform.GetChild(1), 1.04f));
    }

    void BuildIndonesiaOverlay()
    {
        indoOverlay = new GameObject("IndonesiaOverlay", typeof(RectTransform));
        indoOverlay.transform.SetParent(petaPanel.transform, false);
        Stretch(indoOverlay.GetComponent<RectTransform>());
        var dim = MakeImage(indoOverlay.transform, square, new Color(0.12f, 0.08f, 0.05f, 0.55f));
        Stretch(dim.rectTransform);

        var card = MakePaperBox(indoOverlay.transform, PaperCard, PaperBorder, 22f, 6f, -9f);
        Place(card.transform.parent.GetComponent<RectTransform>(), 0f, 30f, 1060f, 900f);

        var ribbon = BuildPaperRibbon(card.transform, 0f, 400f, 560f, 96f, PaperCard, RibbonTailRed);
        var rt = MakeText(ribbon.body.transform, "Peta Nusantara", 46, PaperInk, true);
        Stretch(rt.rectTransform);
        var sub = MakeText(card.transform, "7 region · 38 provinsi", 30, PaperInkSoft, true);
        Place(sub.rectTransform, 0f, 315f, 900f, 44f);

        const float mw = 1020f, mh = 1020f * 460f / 1080f;
        var map = MakeImage(card.transform, BantenArt("peta_indonesia"), Color.white);
        map.raycastTarget = false;
        Place(map.rectTransform, 0f, 60f, mw, mh);

        var data = Resources.Load<TextAsset>("Banten/peta_indonesia_data");
        var indo = data != null ? JsonUtility.FromJson<IndonesiaMapData>(data.text) : null;
        if (indo != null && indo.regions != null)
        {
            foreach (var reg in indo.regions)
            {
                bool aktif = Nusantara.RegionAktif(reg.id);
                float x = (reg.label[0] / indo.canvas[0] - 0.5f) * mw;
                float y = 60f + (0.5f - reg.label[1] / indo.canvas[1]) * mh;
                string label = aktif ? $"{reg.nama}\nBanten terbuka" : $"{reg.nama}\nSegera hadir";
                var pill = MakePaperBox(card.transform, aktif ? Hex(0xb9c785) : RegionGrey, PaperBorder, 10f, 3f, -4f);
                var pillRt = pill.transform.parent.GetComponent<RectTransform>();
                Place(pillRt, x, y, reg.nama.Length > 12 ? 230f : 156f, 66f);
                var t = MakeText(pill.transform, label, 20, PaperInk, true);
                t.lineSpacing = 0.8f;
                Stretch(t.rectTransform, 2f);
                if (!aktif)
                {
                    var lk = MakeImage(pill.transform, padlockIconSprite, Color.white);
                    lk.raycastTarget = false;
                    Place(lk.rectTransform, pillRt.sizeDelta.x * 0.5f - 4f, 26f, 30f, 30f);
                }
                var b = pill.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                string nama = reg.nama;
                if (aktif) b.onClick.AddListener(() => indoOverlay.SetActive(false));
                else b.onClick.AddListener(() => ShowPilotToast($"{nama}: Segera hadir"));
            }
        }

        var note = MakeText(card.transform, "Bebaskan 38 provinsi, lalu hadapi Sang Senyap.", 28, PaperInk, false);
        Place(note.rectTransform, 0f, -250f, 960f, 50f);
        MakePaperButton(card.transform, "Tutup", 0f, -350f, 360f, 100f, MenuBtnFill, PaperBorder, PaperInk, 40, () => indoOverlay.SetActive(false));
        indoOverlay.SetActive(false);
    }

    // ------------------------------------------------------------------------
    // TAS PUSAKA
    // ------------------------------------------------------------------------

    public void ShowTas(System.Action onDepart)
    {
        EnterPilotScreen(ScreenTas, tasPanel);
        if (save == null) save = SaveStore.Load();
        tasDepart = onDepart;
        tasDepartBtn.SetActive(onDepart != null);
        tasBuangArmed = -1;
        tasInfoText.text = "Ketuk pusaka untuk dibawa atau ditinggal (maks 3).";
        RefreshTas();
    }

    void RefreshTas()
    {
        var ids = Nusantara.TasPockets(save, TasPocketCount);
        for (int i = 0; i < TasPocketCount; i++)
        {
            tasPocketIds[i] = ids[i];
            bool has = ids[i] != null;
            tasPocketIcons[i].gameObject.SetActive(has);
            tasPocketMarks[i].transform.parent.gameObject.SetActive(!has);
            tasPocketChecks[i].SetActive(has && save.InLoadout(ids[i]));
            if (has) tasPocketIcons[i].sprite = PusakaIcon(System.Enum.Parse<PusakaId>(ids[i]));
        }
        var lo = save.Loadout();
        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            bool has = i < lo.Count;
            tasLoadoutIcons[i].gameObject.SetActive(has);
            tasLoadoutNames[i].text = has ? Battle.PusakaName(lo[i]) : "kosong";
            if (has) tasLoadoutIcons[i].sprite = PusakaIcon(lo[i]);
        }
        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            bool has = i < save.sabuk.Count && System.Enum.TryParse<ItemId>(save.sabuk[i], out _);
            tasSabukIcons[i].gameObject.SetActive(has);
            tasBuangBtns[i].SetActive(has);
            tasBuangLabels[i].text = tasBuangArmed == i ? "Yakin?" : "Buang";
            if (!has) { tasSabukNames[i].text = "kosong"; continue; }
            var id = System.Enum.Parse<ItemId>(save.sabuk[i]);
            tasSabukIcons[i].sprite = ItemIcon(id);
            tasSabukNames[i].text = Battle.ItemName(id);
        }
    }

    void OnTasPocketTap(int i)
    {
        string id = tasPocketIds[i];
        if (id == null) { tasInfoText.text = "Kantong kosong: pusaka provinsi lain belum didapat."; return; }
        var pid = System.Enum.Parse<PusakaId>(id);
        bool wasIn = save.InLoadout(id);
        if (!save.ToggleLoadout(id))
        {
            tasInfoText.text = "Maks 3 pusaka. Keluarkan satu dulu.";
            return;
        }
        tasInfoText.text = $"{Battle.PusakaName(pid)} {(wasIn ? "ditinggal" : "dibawa")}. {Battle.PusakaDescription(pid)}";
        SaveCurrentProgress();
        RefreshTas();
    }

    void OnTasLoadoutTap(int i)
    {
        var lo = save.Loadout();
        if (i >= lo.Count) return;
        save.ToggleLoadout(lo[i].ToString());
        tasInfoText.text = $"{Battle.PusakaName(lo[i])} ditinggal di tas.";
        SaveCurrentProgress();
        RefreshTas();
    }

    void OnTasBuangTap(int i)
    {
        if (i >= save.sabuk.Count) return;
        if (tasBuangArmed != i) { tasBuangArmed = i; RefreshTas(); return; }
        string nm = System.Enum.TryParse<ItemId>(save.sabuk[i], out var id) ? Battle.ItemName(id) : save.sabuk[i];
        save.sabuk.RemoveAt(i);
        tasBuangArmed = -1;
        tasInfoText.text = $"{nm} dibuang dari sabuk.";
        SaveCurrentProgress();
        RefreshTas();
    }

    void OnTasDepart()
    {
        var cb = tasDepart;
        tasDepart = null;
        cb?.Invoke();
    }

    void BuildTasPanel()
    {
        tasPanel = new GameObject("TasPusakaPanel", typeof(RectTransform));
        tasPanel.transform.SetParent(safeRoot, false);
        Stretch(tasPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(tasPanel.transform, "TasPaper", PaperBgCream);

        var ribbon = BuildPaperRibbon(tasPanel.transform, 0f, 830f, 520f, 110f, PaperCard, RibbonTailRed);
        var rt = MakeText(ribbon.body.transform, "Tas Pusaka", 56, PaperInk, true);
        Stretch(rt.rectTransform);

        const float tasSize = 820f;
        float k = tasSize / 1024f;
        var tas = MakeImage(tasPanel.transform, BantenArt("tas_pusaka"), Color.white);
        tas.raycastTarget = false;
        Place(tas.rectTransform, 0f, 340f, tasSize, tasSize);
        for (int i = 0; i < TasPocketCount; i++)
        {
            var pocket = new GameObject("Kantong_" + i, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            pocket.SetParent(tas.transform, false);
            Place(pocket, TasPocketPx[i].x * k, TasPocketPx[i].y * k, 128f, 118f);
            var hit = pocket.GetComponent<Image>();
            hit.color = Color.clear;
            int idx = i;
            var b = pocket.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => OnTasPocketTap(idx));

            tasPocketIcons[i] = MakeImage(pocket, null, Color.white);
            tasPocketIcons[i].preserveAspect = true;
            tasPocketIcons[i].raycastTarget = false;
            Stretch(tasPocketIcons[i].rectTransform, 2f);
            var sil = MakeImage(pocket, circle, new Color(0.23f, 0.13f, 0.06f, 0.55f));
            sil.raycastTarget = false;
            Place(sil.rectTransform, 0f, -6f, 84f, 84f);
            tasPocketMarks[i] = MakeText(sil.transform, "?", 60, new Color(0.96f, 0.93f, 0.86f, 0.9f), true);
            Stretch(tasPocketMarks[i].rectTransform);
            var chk = MakeImage(pocket, circle, HeroHpFill);
            chk.raycastTarget = false;
            Place(chk.rectTransform, 50f, 44f, 46f, 46f);
            var ct = MakeImage(chk.transform, checkSprite, Color.white);
            ct.raycastTarget = false;
            Stretch(ct.rectTransform, 6f);
            tasPocketChecks[i] = chk.gameObject;
        }

        var infoBox = MakePaperBox(tasPanel.transform, PaperCard, PaperBorder, 14f, 4f, -6f);
        infoBox.raycastTarget = false;
        Place(infoBox.transform.parent.GetComponent<RectTransform>(), 0f, -120f, 980f, 100f);
        tasInfoText = MakeText(infoBox.transform, "", 28, PaperInk, true);
        Stretch(tasInfoText.rectTransform, 10f);

        var lol = MakeText(tasPanel.transform, "Dibawa (maks 3)", 32, PaperInkSoft, true);
        Place(lol.rectTransform, 0f, -210f, 700f, 46f);
        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            int idx = i;
            var b = MakePaperButton(tasPanel.transform, "", (i - 1) * 320f, -300f, 290f, 120f, PaperCard, PaperBorder, PaperInk, 28, () => OnTasLoadoutTap(idx));
            var face = b.targetGraphic.transform;
            tasLoadoutIcons[i] = MakeImage(face, null, Color.white);
            tasLoadoutIcons[i].preserveAspect = true;
            tasLoadoutIcons[i].raycastTarget = false;
            Place(tasLoadoutIcons[i].rectTransform, -90f, 0f, 92f, 92f);
            tasLoadoutNames[i] = MakeText(face, "", 26, PaperInk, true);
            Place(tasLoadoutNames[i].rectTransform, 45f, 0f, 180f, 100f);
        }

        var sbl = MakeText(tasPanel.transform, "Sabuk item (maks 3)", 32, PaperInkSoft, true);
        Place(sbl.rectTransform, 0f, -415f, 700f, 46f);
        for (int i = 0; i < SaveData.MaxSabuk; i++)
        {
            int idx = i;
            var slot = MakePaperBox(tasPanel.transform, PaperCardAlt, PaperBorder, 14f, 4f, -6f);
            slot.raycastTarget = false;
            Place(slot.transform.parent.GetComponent<RectTransform>(), (i - 1) * 320f, -505f, 290f, 120f);
            tasSabukIcons[i] = MakeImage(slot.transform, null, Color.white);
            tasSabukIcons[i].preserveAspect = true;
            tasSabukIcons[i].raycastTarget = false;
            Place(tasSabukIcons[i].rectTransform, -90f, 0f, 92f, 92f);
            tasSabukNames[i] = MakeText(slot.transform, "", 26, PaperInk, true);
            Place(tasSabukNames[i].rectTransform, 45f, 0f, 180f, 100f);
            var buang = MakePaperButton(tasPanel.transform, "", (i - 1) * 320f, -610f, 200f, 70f, DangerBtnFill, DangerBtnBorder, PaperCard, 28, () => OnTasBuangTap(idx));
            tasBuangLabels[i] = MakeText(buang.targetGraphic.transform, "Buang", 28, PaperCard, true);
            Stretch(tasBuangLabels[i].rectTransform);
            tasBuangBtns[i] = buang.gameObject;
        }

        MakePaperButton(tasPanel.transform, "Kembali", -330f, -790f, 300f, 120f, MenuBtnFill, PaperBorder, PaperInk, 40, () => ShowBantenMap());
        tasDepartBtn = MakePaperButton(tasPanel.transform, "Berangkat!", 160f, -790f, 560f, 130f, AttackBtnFill, AttackBtnBorder, Color.white, 52, OnTasDepart).gameObject;
        tasPanel.SetActive(false);
    }

    // ------------------------------------------------------------------------
    // KARTU PROVINSI + ALBUM NUSANTARA
    // ------------------------------------------------------------------------

    public void ShowKartu(bool baruDidapat, System.Action onBack)
    {
        EnterPilotScreen(ScreenKartu, kartuPanel);
        kartuBack = onBack;
        kartuBackLabel.text = baruDidapat ? "Ke Peta" : "Kembali";
        kartuNewBanner.gameObject.SetActive(baruDidapat);

        var p = banten;
        var k = p != null ? p.kartu : null;
        if (k == null) { kartuTitle.text = "Kartu belum ada"; return; }
        kartuTitle.text = p.nama.ToUpper();
        kartuSub.text = $"Region {p.region} · Kartu Provinsi";
        kartuIbukota.text = $"Ibu kota: {p.ibukota}";
        kartuRumah.sprite = BantenArt(k.gambar);
        kartuRumahCaption.text = k.rumahAdat;
        var sb = new System.Text.StringBuilder();
        foreach (var h in k.hewan) sb.Append(sb.Length > 0 ? "\n" : "").Append($"{h.nama}: {h.status}");
        kartuHewan.text = sb.ToString();
        kartuLegenda.text = $"{k.legendaNama}. {k.legenda}";
        kartuPusaka.text = $"{k.pusakaNama}. {k.pusakaDesc}";
        kartuKata.text = $"\"{k.kataDaerah}\" = {k.artiKata} ({k.bahasa})";
        if (System.Enum.TryParse<PusakaId>(p.pusaka, out var pid)) kartuPusakaIcon.sprite = PusakaIcon(pid);
        kartuNewBanner.text = $"Kartu Provinsi {p.nama} didapat!  {k.pusakaNama} masuk Tas Pusaka!";
        if (baruDidapat) StartCoroutine(Pop(kartuPanel.transform.GetChild(1), 1.06f));
    }

    void BuildKartuPanel()
    {
        kartuPanel = new GameObject("KartuPanel", typeof(RectTransform));
        kartuPanel.transform.SetParent(safeRoot, false);
        Stretch(kartuPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(kartuPanel.transform, "KartuPaper", Hex(0xd9c9a8));

        var card = MakePaperBox(kartuPanel.transform, PaperCard, PaperBorder, 26f, 7f, -10f);
        var cardRt = card.transform.parent.GetComponent<RectTransform>();
        Place(cardRt, 0f, 10f, 980f, 1560f);
        var c = card.transform;

        var ribbon = BuildPaperRibbon(c, 0f, 720f, 520f, 104f, PaperCard, RibbonTailRed);
        kartuTitle = MakeText(ribbon.body.transform, "", 56, PaperInk, true);
        Stretch(kartuTitle.rectTransform);
        kartuSub = MakeText(c, "", 28, PaperInkSoft, true);
        Place(kartuSub.rectTransform, 0f, 630f, 900f, 44f);

        kartuRumah = MakeImage(c, null, Color.white);
        kartuRumah.preserveAspect = true;
        kartuRumah.raycastTarget = false;
        Place(kartuRumah.rectTransform, -235f, 380f, 420f, 420f);
        kartuRumahCaption = MakeText(c, "", 28, PaperInk, true);
        Place(kartuRumahCaption.rectTransform, -235f, 150f, 440f, 44f);

        var mapEdge = MakePaperBox(c, PaperBorder, PaperBorder, 8f, 4f, -6f);
        Place(mapEdge.transform.parent.GetComponent<RectTransform>(), 235f, 400f, 412f, 312f);
        kartuMiniMap = new GameObject("PetaKecil", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        kartuMiniMap.transform.SetParent(mapEdge.transform, false);
        Stretch(kartuMiniMap.rectTransform, 6f);
        var petaSp = BantenArt("peta_banten");
        if (petaSp != null)
        {
            kartuMiniMap.texture = petaSp.texture;
            // potong lembar 1080x1920 ke daratan Banten (x 60..1040, y 540..1260 dari atas)
            kartuMiniMap.uvRect = new Rect(60f / 1080f, 1f - 1260f / 1920f, 980f / 1080f, 720f / 1920f);
        }
        kartuMiniMap.raycastTarget = false;
        kartuIbukota = MakeText(c, "", 32, PaperInk, true);
        Place(kartuIbukota.rectTransform, 235f, 205f, 440f, 48f);

        kartuHewan = KartuSection(c, "Hewan khas", 60f, 110f);
        kartuLegenda = KartuSection(c, "Legenda", -150f, 110f);
        kartuPusaka = KartuSection(c, "Pusaka", -360f, 90f);
        kartuPusaka.rectTransform.anchoredPosition += new Vector2(70f, 0f);
        kartuPusaka.rectTransform.sizeDelta = new Vector2(740f, 90f);
        kartuPusakaIcon = MakeImage(c, null, Color.white);
        kartuPusakaIcon.preserveAspect = true;
        kartuPusakaIcon.raycastTarget = false;
        Place(kartuPusakaIcon.rectTransform, -385f, -420f, 100f, 100f);
        kartuKata = KartuSection(c, "Kata daerah", -560f, 70f);

        kartuNewBanner = MakeText(kartuPanel.transform, "", 30, PaperInk, true);
        AnchorTo(kartuNewBanner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -40f));
        kartuNewBanner.rectTransform.sizeDelta = new Vector2(1040f, 60f);

        var back = MakePaperButton(kartuPanel.transform, "", 0f, 0f, 380f, 110f, AttackBtnFill, AttackBtnBorder, Color.white, 44, () => kartuBack?.Invoke());
        AnchorTo(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(-210f, 75f));
        kartuBackLabel = MakeText(back.targetGraphic.transform, "", 44, Color.white, true);
        Stretch(kartuBackLabel.rectTransform);
        var album = MakePaperButton(kartuPanel.transform, "Album", 0f, 0f, 300f, 110f, GoldPaper, PaperBorder, PaperInk, 42,
            () => { var b = kartuBack; ShowAlbum(() => { if (b != null) b(); }); });
        AnchorTo(album.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(200f, 75f));
        kartuPanel.SetActive(false);
    }

    Text KartuSection(Transform c, string heading, float y, float bodyH)
    {
        var h = MakeText(c, heading, 28, PaperInkSoft, true);
        h.alignment = TextAnchor.MiddleLeft;
        Place(h.rectTransform, 0f, y, 880f, 40f);
        var line = MakeImage(c, square, new Color(0.42f, 0.27f, 0.14f, 0.35f));
        line.raycastTarget = false;
        Place(line.rectTransform, 0f, y - 24f, 880f, 3f);
        var body = MakeText(c, "", 31, PaperInk, false);
        body.alignment = TextAnchor.UpperLeft;
        Place(body.rectTransform, 0f, y - 32f - bodyH * 0.5f, 880f, bodyH);
        return body;
    }

    public void ShowAlbum(System.Action onBack)
    {
        EnterPilotScreen(ScreenAlbum, albumPanel);
        if (save == null) save = SaveStore.Load();
        albumBack = onBack ?? ShowTitle;
        albumProgress.text = $"{save.kartu.Count}/{Nusantara.TotalProvinsi} kartu";
        SetAlbumPage(0);
    }

    void SetAlbumPage(int page)
    {
        albumPage = (page + Nusantara.Regions.Length) % Nusantara.Regions.Length;
        var reg = Nusantara.Regions[albumPage];
        int n = reg.provinsi.Length;
        int got = 0;
        foreach (var id in reg.provinsi) if (save.kartu.Contains(id)) got++;
        albumPageTitle.text = $"{reg.nama}  ·  {got}/{n}";

        int cols = n > 6 ? 4 : 3;
        float w = cols == 3 ? 290f : 225f, h = w * 1.3f, gap = 24f;
        int rows = (n + cols - 1) / cols;
        for (int i = 0; i < AlbumMaxSlots; i++)
        {
            bool show = i < n;
            albumSlots[i].SetActive(show);
            if (!show) continue;
            int r = i / cols, col = i % cols;
            int inRow = Mathf.Min(cols, n - r * cols);
            float x = (col - (inRow - 1) * 0.5f) * (w + gap);
            float y = 40f + ((rows - 1) * 0.5f - r) * (h + gap);
            Place(albumSlots[i].GetComponent<RectTransform>(), x, y, w, h);

            string id = reg.provinsi[i];
            bool owned = save.kartu.Contains(id);
            albumSlotIds[i] = owned ? id : null;
            albumSlotFaces[i].color = owned ? PaperCard : new Color(0.84f, 0.79f, 0.70f, 1f);
            albumSlotPics[i].gameObject.SetActive(owned);
            albumSlotMarks[i].gameObject.SetActive(!owned);
            albumSlotNames[i].text = owned && id == banten?.id ? banten.nama : "";
            if (owned) albumSlotPics[i].sprite = BantenArt(banten.kartu.gambar);
        }
        for (int i = 0; i < albumDots.Length; i++)
            albumDots[i].color = i == albumPage ? GoldPaper : new Color(0.42f, 0.27f, 0.14f, 0.35f);
    }

    void OnAlbumSlotTap(int i)
    {
        // shortcut: hanya Banten punya data kartu; provinsi lain menyusul bersama file provinsi/<id>.json
        if (albumSlotIds[i] == null || banten == null || albumSlotIds[i] != banten.id)
        {
            ShowPilotToast("Kartu belum didapat.");
            return;
        }
        int page = albumPage;
        var back = albumBack;
        ShowKartu(false, () => { ShowAlbum(back); SetAlbumPage(page); });
    }

    void BuildAlbumPanel()
    {
        albumPanel = new GameObject("AlbumPanel", typeof(RectTransform));
        albumPanel.transform.SetParent(safeRoot, false);
        Stretch(albumPanel.GetComponent<RectTransform>());
        MakeTiledPaperBg(albumPanel.transform, "AlbumPaper", Hex(0xd9c9a8));

        var book = MakePaperBox(albumPanel.transform, PaperCard, PaperBorder, 26f, 7f, -10f);
        Place(book.transform.parent.GetComponent<RectTransform>(), 0f, 20f, 1020f, 1500f);
        var ribbon = BuildPaperRibbon(albumPanel.transform, 0f, 790f, 600f, 110f, PaperCard, RibbonTailRed);
        var rt = MakeText(ribbon.body.transform, "Album Nusantara", 52, PaperInk, true);
        Stretch(rt.rectTransform);
        albumProgress = MakeText(albumPanel.transform, "", 30, PaperInkSoft, true);
        Place(albumProgress.rectTransform, 0f, 690f, 600f, 44f);
        albumPageTitle = MakeText(albumPanel.transform, "", 44, PaperInk, true);
        Place(albumPageTitle.rectTransform, 0f, 620f, 900f, 60f);

        for (int i = 0; i < AlbumMaxSlots; i++)
        {
            int idx = i;
            var face = MakePaperBox(albumPanel.transform, PaperCard, PaperBorder, 16f, 4f, -6f);
            albumSlots[i] = face.transform.parent.gameObject;
            albumSlotFaces[i] = face;
            var b = face.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => OnAlbumSlotTap(idx));
            albumSlotPics[i] = MakeImage(face.transform, null, Color.white);
            albumSlotPics[i].preserveAspect = true;
            albumSlotPics[i].raycastTarget = false;
            var pr = albumSlotPics[i].rectTransform;
            pr.anchorMin = new Vector2(0f, 0.25f);
            pr.anchorMax = new Vector2(1f, 1f);
            pr.offsetMin = new Vector2(10f, 0f);
            pr.offsetMax = new Vector2(-10f, -10f);
            albumSlotMarks[i] = MakeText(face.transform, "?", 110, SilhouetteInk, true);
            Stretch(albumSlotMarks[i].rectTransform);
            albumSlotNames[i] = MakeText(face.transform, "", 30, PaperInk, true);
            var nr = albumSlotNames[i].rectTransform;
            nr.anchorMin = new Vector2(0f, 0f);
            nr.anchorMax = new Vector2(1f, 0.25f);
            nr.offsetMin = nr.offsetMax = Vector2.zero;
        }

        MakePaperButton(albumPanel.transform, "<", -400f, -650f, 120f, 110f, MenuBtnFill, PaperBorder, PaperInk, 56, () => SetAlbumPage(albumPage - 1));
        MakePaperButton(albumPanel.transform, ">", 400f, -650f, 120f, 110f, MenuBtnFill, PaperBorder, PaperInk, 56, () => SetAlbumPage(albumPage + 1));
        for (int i = 0; i < albumDots.Length; i++)
        {
            albumDots[i] = MakeImage(albumPanel.transform, circle, Color.white);
            albumDots[i].raycastTarget = false;
            Place(albumDots[i].rectTransform, (i - 3f) * 46f, -650f, 26f, 26f);
        }
        MakePaperButton(albumPanel.transform, "Kembali", 0f, -830f, 360f, 110f, AttackBtnFill, AttackBtnBorder, Color.white, 44, () => albumBack?.Invoke());
        albumPanel.SetActive(false);
    }

    // Screenshot helper (Editor/MCP): save sementara, tidak ditulis ke PlayerPrefs.
    bool DebugShowPilotScreen(string mode)
    {
        if (mode != "komik_1" && mode != "peta_banten" && mode != "peta_awal_banten" && mode != "tas_pusaka" &&
            mode != "kartu_banten" && mode != "album" && mode != "indonesia" && mode != "ending")
            return false;
        isDebugMode = true;
        save = new SaveData();
        run = null;
        if (mode == "tas_pusaka" || mode == "kartu_banten" || mode == "album" || mode == "ending")
        {
            save.pusaka.Add("GolokCiomas");
            save.provinsiBebas.Add("banten");
            save.kartu.Add("banten");
            save.TryAddItem(ItemId.JamuSehat);
            save.TryAddItem(ItemId.DaunSirih);
        }
        switch (mode)
        {
            case "komik_1": ShowKomik(ShowTitle); break;
            case "peta_awal_banten": ShowBantenMap(); break;
            case "peta_banten":
            case "indonesia":
                save.TryAddItem(ItemId.SambalPedas);
                run = new BantenRun(banten, save, dictionary, 77);
                battle = run.Battle;
                battle.EnemyIndex = 2;
                ShowBantenMap();
                if (mode == "indonesia") ShowIndonesia();
                break;
            case "tas_pusaka": ShowTas(StartBantenRun); break;
            case "kartu_banten": ShowKartu(true, () => ShowBantenMap()); break;
            case "album": ShowAlbum(ShowTitle); break;
            case "ending": ShowBantenEnding(); break;
        }
        return true;
    }

    // ------------------------------------------------------------------------

    void BuildPilotPanels()
    {
        BuildKomikPanel();
        BuildBantenMapPanel();
        BuildTasPanel();
        BuildKartuPanel();
        BuildAlbumPanel();
        BuildEndingPanel();

        var toast = MakePaperBox(safeRoot, Hex(0x3d3428), PaperBorder, 14f, 4f, -6f);
        toast.raycastTarget = false;
        pilotToastGo = toast.transform.parent.gameObject;
        AnchorTo(pilotToastGo.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f));
        pilotToastGo.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 90f);
        pilotToastText = MakeText(toast.transform, "", 32, NightTextCream, true);
        Stretch(pilotToastText.rectTransform, 8f);
        pilotToastGo.SetActive(false);
    }

    static void AnchorTo(RectTransform rt, Vector2 anchor, Vector2 pos)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
    }
}

// Tap = lanjut, geser kiri/kanan = maju/mundur (komik bisu).
public class PilotSwipe : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public System.Action<int> onStep;
    bool dragging;

    public void OnPointerClick(PointerEventData e)
    {
        if (!dragging) onStep?.Invoke(1);
    }

    public void OnBeginDrag(PointerEventData e) => dragging = true;
    public void OnDrag(PointerEventData e) { }

    public void OnEndDrag(PointerEventData e)
    {
        float dx = e.position.x - e.pressPosition.x;
        if (Mathf.Abs(dx) > 60f) onStep?.Invoke(dx < 0f ? 1 : -1);
        dragging = false;
    }
}
