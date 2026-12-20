using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Layar peta pilot "Bab 1: Tanah Jawa" (TASK-006).
// Memakai 3 lembar peta dasar 1440x1920 dari garis pantai Jawa asli (Natural Earth)
// dan data node dari Resources/peta_jawa_data.json tanpa hardcode posisi.
public class MapScreen : MonoBehaviour
{
    [Serializable]
    public class MapData
    {
        public float[] canvas;
        public MapNodeData[] nodes;
    }

    [Serializable]
    public class MapNodeData
    {
        public string id;
        public string name;
        public float lon;
        public float lat;
        public float[] px;
        public float[] uv;
        public int pilot_stage;
        public string enemy;
    }

    public struct Assets
    {
        public Font fontBold;
        public Font fontRegular;
        public Sprite square;
        public Sprite circle;
        public Sprite paperCard;
        public Sprite paperCardFlat;
        public Sprite paperBar;
        public Sprite ribbonTailL;
        public Sprite ribbonTailR;
        public Sprite padlock;
        public Sprite dashedSlot;
        public Sprite[] mapTiles;
        public Func<PusakaId, Sprite> pusakaIcon;
        public GameObject heroPrefab;
        public GameObject tuyulPrefab;
        public GameObject genderuwoPrefab;
        public GameObject butoPrefab;
    }

    static readonly Color PaperCard = Hex(0xf4ecdc);
    static readonly Color PaperCardAlt = Hex(0xebe0ca);
    static readonly Color PaperLocked = Hex(0xd4cab4);
    static readonly Color PaperBorder = Hex(0x6a4524);
    static readonly Color PaperInk = Hex(0x3a2414);
    static readonly Color PaperInkSoft = Hex(0x6c5038);
    static readonly Color PaperShadow = new Color(90f / 255f, 58f / 255f, 30f / 255f, 0.35f);
    static readonly Color PaperShadowStrong = new Color(74f / 255f, 44f / 255f, 20f / 255f, 0.42f);
    static readonly Color RibbonTailRed = Hex(0xc44c34);
    static readonly Color GoldPaper = Hex(0xe2ae45);
    static readonly Color BossRed = Hex(0xc4473a);
    static readonly Color HeroHpFill = Hex(0x7fb05a);
    static readonly Color HeroHpText = Hex(0x3b6b28);
    static readonly Color HpTrackDark = Hex(0x5a432f);
    static readonly Color SeaBackdrop = Hex(0x76a8b2);
    static readonly Color MenuBtnFill = Hex(0xe8dcc4);
    static readonly Color AttackBtnFill = Hex(0x6ea34e);
    static readonly Color ShuffleBtnFill = Hex(0x8864a8);
    static readonly Color DangerBtnFill = Hex(0xc4473a);

    class NodeView
    {
        public MapNodeData data;
        public RectTransform root;
        public Image pulseRing;
        public Image fill;
        public Text numText;
        public Image lockIcon;
        public Image checkIcon;
        public Button button;
        public bool isActive;
    }

    Assets assets;
    MapData mapData;
    Sprite checkIconSprite;

    Action onStartActiveBattle;
    Action onRestartRun;
    Action onBackToTitle;

    RectTransform rootRect;
    RectTransform viewportRect;
    RectTransform contentRect;
    ScrollRect scrollRect;
    readonly RectTransform[] tileRects = new RectTransform[3];

    RectTransform nodesLayer;
    RectTransform charsLayer;
    readonly List<NodeView> nodeViews = new List<NodeView>();
    readonly Dictionary<int, NodeView> pilotNodeByStage = new Dictionary<int, NodeView>();

    PaperPuppet heroPuppet;
    readonly PaperPuppet[] enemyPuppets = new PaperPuppet[3];

    // Minimap
    GameObject minimapRootGo;
    RectTransform minimapAreaRect;
    RectTransform minimapViewportBox;
    readonly Image[] minimapPilotDots = new Image[3];

    // Run HUD (bottom strip)
    Text hudHpText;
    Image hudHpFill;
    readonly GameObject[] hudSlotFilled = new GameObject[Battle.MaxPusaka];
    readonly GameObject[] hudSlotEmpty = new GameObject[Battle.MaxPusaka];
    readonly Image[] hudSlotIcons = new Image[Battle.MaxPusaka];
    readonly Text[] hudSlotNames = new Text[Battle.MaxPusaka];

    // Toast & Pause menu
    GameObject toastGo;
    RectTransform toastRect;
    Text toastText;
    float toastTimer;
    GameObject mapPausePanel;

    Battle currentBattle;
    float mapScale = 1f;
    float lastViewportW = -1f;
    float lastViewportH = -1f;
    float canvasW = 4320f;
    float canvasH = 1920f;
    bool isAnimatingTransition;

    public bool IsPauseOpen => mapPausePanel != null && mapPausePanel.activeSelf;
    public MapData Data => mapData;

    public static MapData LoadMapDataFromResources()
    {
        var ta = Resources.Load<TextAsset>("peta_jawa_data");
        if (ta == null)
        {
            Debug.LogError("Resources/peta_jawa_data.json tidak ditemukan.");
            return null;
        }
        return JsonUtility.FromJson<MapData>(ta.text);
    }

    public void Initialize(Assets sharedAssets, Action startBattleCb, Action restartRunCb, Action backToTitleCb)
    {
        assets = sharedAssets;
        onStartActiveBattle = startBattleCb;
        onRestartRun = restartRunCb;
        onBackToTitle = backToTitleCb;

        mapData = LoadMapDataFromResources();
        if (mapData != null && mapData.canvas != null && mapData.canvas.Length >= 2)
        {
            canvasW = mapData.canvas[0];
            canvasH = mapData.canvas[1];
        }

        checkIconSprite = MakeCheckPaperSprite(64);
        BuildUi();
    }

    public void Show(Battle battle, int justDefeatedStage = 0, bool instantCenter = false)
    {
        currentBattle = battle;
        isAnimatingTransition = false;
        StopAllCoroutines();
        if (mapPausePanel != null) mapPausePanel.SetActive(false);
        HideToast();

        gameObject.SetActive(true);
        UpdateMapLayout(true);
        RefreshNodeAndHudStates(justDefeatedStage);

        int activeStage = GetActivePilotStage();
        if (justDefeatedStage > 0 && justDefeatedStage <= 3 && !battle.Won && activeStage != justDefeatedStage)
        {
            StartCoroutine(TransitionAfterVictoryRoutine(justDefeatedStage, activeStage));
        }
        else
        {
            PlaceHeroAtStage(activeStage);
            FocusOnStage(activeStage, instantCenter);
        }
    }

    public void Hide()
    {
        StopAllCoroutines();
        isAnimatingTransition = false;
        HideToast();
        if (mapPausePanel != null) mapPausePanel.SetActive(false);
        gameObject.SetActive(false);
    }

    public void SetPauseOpen(bool open)
    {
        if (mapPausePanel != null) mapPausePanel.SetActive(open);
    }

    int GetActivePilotStage()
    {
        if (currentBattle == null) return 1;
        if (currentBattle.Won) return 3;
        return Mathf.Clamp(currentBattle.EnemyIndex + 1, 1, 3);
    }

    void RefreshNodeAndHudStates(int justDefeatedStage)
    {
        int completedCount = currentBattle == null ? 0 : (currentBattle.Won ? 3 : currentBattle.EnemyIndex);
        int activeStage = currentBattle != null && !currentBattle.Won ? Mathf.Clamp(currentBattle.EnemyIndex + 1, 1, 3) : 0;

        foreach (var nv in nodeViews)
        {
            int st = nv.data.pilot_stage;
            bool isPilot = st > 0;
            bool isDone = isPilot && st <= completedCount;
            bool isActive = isPilot && st == activeStage;
            nv.isActive = isActive;

            nv.pulseRing.gameObject.SetActive(isActive);
            nv.checkIcon.gameObject.SetActive(isDone);
            nv.lockIcon.gameObject.SetActive(!isDone && !isActive);
            nv.numText.gameObject.SetActive(isActive);

            if (isDone)
            {
                nv.fill.color = GoldPaper;
            }
            else if (isActive)
            {
                nv.fill.color = st == 3 ? BossRed : PaperCard;
                nv.numText.text = st == 3 ? "BOS" : st.ToString();
                nv.numText.color = st == 3 ? PaperCard : PaperInk;
            }
            else
            {
                nv.fill.color = st == 3 ? Hex(0xb48a82) : PaperLocked;
            }
        }

        // Enemies at pilot nodes
        for (int s = 1; s <= 3; s++)
        {
            var ep = enemyPuppets[s - 1];
            if (ep == null) continue;
            bool isDone = s <= completedCount;
            if (!isDone)
            {
                ep.gameObject.SetActive(true);
                ep.ResetToStandby();
            }
            else if (s == justDefeatedStage)
            {
                ep.gameObject.SetActive(true);
                ep.ResetToStandby();
            }
            else
            {
                ep.gameObject.SetActive(false);
            }

            if (minimapPilotDots[s - 1] != null)
                minimapPilotDots[s - 1].color = isDone ? GoldPaper : (s == 3 ? BossRed : PaperCard);
        }

        // Run HUD (HP + 3 Pusaka slots)
        if (currentBattle != null)
        {
            hudHpText.text = $"JEK {currentBattle.PlayerHp}/{currentBattle.PlayerMaxHp}";
            float ratio = Mathf.Clamp01(currentBattle.PlayerHp / (float)Mathf.Max(1, currentBattle.PlayerMaxHp));
            hudHpFill.rectTransform.anchorMax = new Vector2(ratio, 1f);

            for (int i = 0; i < Battle.MaxPusaka; i++)
            {
                bool has = i < currentBattle.Pusaka.Count;
                hudSlotFilled[i].SetActive(has);
                hudSlotEmpty[i].SetActive(!has);
                if (has)
                {
                    var pid = currentBattle.Pusaka[i];
                    hudSlotIcons[i].sprite = assets.pusakaIcon != null ? assets.pusakaIcon(pid) : assets.square;
                    hudSlotNames[i].text = ShortPusakaName(pid);
                }
            }
        }
    }

    static string ShortPusakaName(PusakaId id) => id switch
    {
        PusakaId.KerisAksara => "Keris",
        PusakaId.LontarAntiLowbat => "Lontar",
        PusakaId.GasingTurbo => "Gasing",
        _ => Battle.PusakaName(id)
    };

    IEnumerator TransitionAfterVictoryRoutine(int fromStage, int toStage)
    {
        isAnimatingTransition = true;
        PlaceHeroAtStage(fromStage);
        FocusOnStage(fromStage, true);

        var defeatedPuppet = (fromStage >= 1 && fromStage <= 3) ? enemyPuppets[fromStage - 1] : null;
        if (defeatedPuppet != null)
        {
            defeatedPuppet.Defeat(false);
            yield return new WaitForSeconds(0.75f);
            defeatedPuppet.gameObject.SetActive(false);
        }

        Vector2 startPos = HeroPosForStage(fromStage);
        Vector2 endPos = HeroPosForStage(toStage);
        float startScroll = scrollRect.horizontalNormalizedPosition;
        float targetScroll = ComputeNormalizedScrollForStage(toStage);

        const float dur = 0.80f;
        var heroRt = heroPuppet != null ? heroPuppet.GetComponent<RectTransform>() : null;
        for (float t = 0f; t < 1f; t += Time.deltaTime / dur)
        {
            float u = Mathf.Clamp01(t);
            float ease = u * u * (3f - 2f * u);
            if (heroRt != null)
            {
                Vector2 p = Vector2.Lerp(startPos, endPos, ease);
                // Two lively papercraft hops along the path
                float hop = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2f)) * (72f * mapScale);
                heroRt.anchoredPosition = p + new Vector2(0f, hop);
            }
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(startScroll, targetScroll, ease);
            UpdateMinimapViewportBox();
            yield return null;
        }

        if (heroRt != null) heroRt.anchoredPosition = endPos;
        scrollRect.horizontalNormalizedPosition = targetScroll;
        UpdateMinimapViewportBox();
        isAnimatingTransition = false;
    }

    public void FocusOnStage(int stage, bool instant)
    {
        float target = ComputeNormalizedScrollForStage(stage);
        if (instant)
        {
            scrollRect.horizontalNormalizedPosition = target;
            UpdateMinimapViewportBox();
            return;
        }
        StartCoroutine(SmoothScrollRoutine(target, 0.40f));
    }

    IEnumerator SmoothScrollRoutine(float targetNorm, float duration)
    {
        float start = scrollRect.horizontalNormalizedPosition;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float u = Mathf.Clamp01(t);
            float ease = 1f - Mathf.Pow(1f - u, 3f);
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(start, targetNorm, ease);
            UpdateMinimapViewportBox();
            yield return null;
        }
        scrollRect.horizontalNormalizedPosition = targetNorm;
        UpdateMinimapViewportBox();
    }

    float ComputeNormalizedScrollForStage(int stage)
    {
        if (!pilotNodeByStage.TryGetValue(stage, out var nv)) return 0f;
        float contentW = canvasW * mapScale;
        float viewW = viewportRect != null ? viewportRect.rect.width : 1080f;
        float scrollable = contentW - viewW;
        if (scrollable <= 1f) return 0f;
        float nodeX = nv.data.px[0] * mapScale;
        float desiredLeft = Mathf.Clamp(nodeX - viewW * 0.5f, 0f, scrollable);
        return desiredLeft / scrollable;
    }

    void PlaceHeroAtStage(int stage)
    {
        if (heroPuppet == null) return;
        heroPuppet.gameObject.SetActive(true);
        heroPuppet.ResetToStandby();
        heroPuppet.GetComponent<RectTransform>().anchoredPosition = HeroPosForStage(stage);
    }

    Vector2 HeroPosForStage(int stage)
    {
        if (!pilotNodeByStage.TryGetValue(stage, out var nv)) return Vector2.zero;
        Vector2 basePos = NodeCanvasPos(nv.data);
        Vector2 offset = stage switch
        {
            1 => new Vector2(-116f, -34f), // Left of Sunda Kelapa node (along road from Ujung Kulon)
            2 => new Vector2(-112f, -34f), // Left of Borobudur node (facing Genderuwo on right)
            _ => new Vector2(-18f, 68f),   // Above Bromo BOS node on sand road from Surabaya (clear of Buto & volcano)
        };
        return basePos + offset * mapScale;
    }

    Vector2 EnemyPosForStage(int stage)
    {
        if (!pilotNodeByStage.TryGetValue(stage, out var nv)) return Vector2.zero;
        Vector2 basePos = NodeCanvasPos(nv.data);
        Vector2 offset = stage switch
        {
            1 => new Vector2(0f, 62f),     // Tuyul above Sunda Kelapa node (matching mockup)
            2 => new Vector2(110f, -32f),  // Genderuwo right of Borobudur node
            _ => new Vector2(-148f, -46f), // Buto left of Bromo BOS node (matching mockup)
        };
        return basePos + offset * mapScale;
    }

    Vector2 NodeCanvasPos(MapNodeData d) => new Vector2(d.px[0] * mapScale, -d.px[1] * mapScale);

    void OnNodeClicked(NodeView nv)
    {
        if (isAnimatingTransition || currentBattle == null) return;
        int st = nv.data.pilot_stage;
        if (st == 0)
        {
            ShowToast("Segera hadir");
            return;
        }
        int completedCount = currentBattle.Won ? 3 : currentBattle.EnemyIndex;
        if (st <= completedCount)
        {
            ShowToast($"{nv.data.name} sudah takluk!");
            return;
        }
        if (nv.isActive)
        {
            onStartActiveBattle?.Invoke();
            return;
        }
        ShowToast("Segera hadir");
    }

    void OnHudPusakaTap(int slotIdx)
    {
        if (currentBattle == null || slotIdx < 0 || slotIdx >= currentBattle.Pusaka.Count) return;
        var pid = currentBattle.Pusaka[slotIdx];
        ShowToast($"{Battle.PusakaName(pid)}: {Battle.PusakaDescription(pid)}");
    }

    public void ShowToast(string msg)
    {
        if (toastGo == null) return;
        toastText.text = msg;
        toastGo.SetActive(true);
        toastTimer = 1.9f;
        toastRect.localScale = Vector3.one * 0.92f;
    }

    void HideToast()
    {
        toastTimer = 0f;
        if (toastGo != null) toastGo.SetActive(false);
    }

    void Update()
    {
        UpdateMapLayout(false);
        UpdateMinimapViewportBox();

        // Gentle pulsing gold ring on active pilot node (zero alloc)
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 3.4f);
        float s = Mathf.Lerp(1.03f, 1.16f, pulse);
        float a = Mathf.Lerp(0.45f, 0.92f, pulse);
        for (int i = 0; i < nodeViews.Count; i++)
        {
            var nv = nodeViews[i];
            if (!nv.isActive || nv.pulseRing == null) continue;
            nv.pulseRing.rectTransform.localScale = new Vector3(s, s, 1f);
            var c = GoldPaper;
            c.a = a;
            nv.pulseRing.color = c;
        }

        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            if (toastRect != null && toastRect.localScale.x < 1f)
            {
                float ns = Mathf.MoveTowards(toastRect.localScale.x, 1f, Time.deltaTime * 2.4f);
                toastRect.localScale = new Vector3(ns, ns, 1f);
            }
            if (toastTimer <= 0f) HideToast();
        }
    }

    void UpdateMapLayout(bool force)
    {
        if (viewportRect == null) return;
        float vw = viewportRect.rect.width;
        float vh = viewportRect.rect.height;
        if (vw <= 1f || vh <= 1f) return;
        if (!force && Mathf.Abs(vw - lastViewportW) < 0.5f && Mathf.Abs(vh - lastViewportH) < 0.5f) return;

        lastViewportW = vw;
        lastViewportH = vh;
        mapScale = vh / canvasH;

        float totalW = canvasW * mapScale;
        contentRect.sizeDelta = new Vector2(totalW, vh);

        float tileW = (canvasW / 3f) * mapScale;
        for (int i = 0; i < 3; i++)
        {
            if (tileRects[i] == null) continue;
            tileRects[i].anchoredPosition = new Vector2(i * tileW, 0f);
            tileRects[i].sizeDelta = new Vector2(tileW + 1f, vh);
        }

        for (int i = 0; i < nodeViews.Count; i++)
        {
            var nv = nodeViews[i];
            nv.root.anchoredPosition = NodeCanvasPos(nv.data);
            nv.root.localScale = Vector3.one * mapScale;
        }

        for (int s = 1; s <= 3; s++)
        {
            var ep = enemyPuppets[s - 1];
            if (ep == null) continue;
            var rt = ep.GetComponent<RectTransform>();
            rt.anchoredPosition = EnemyPosForStage(s);
            float baseScale = s == 1 ? 0.54f : (s == 2 ? 0.45f : 0.43f);
            rt.localScale = Vector3.one * (baseScale * mapScale);
        }

        if (heroPuppet != null)
        {
            var hrt = heroPuppet.GetComponent<RectTransform>();
            hrt.localScale = Vector3.one * (0.48f * mapScale);
            if (!isAnimatingTransition)
                hrt.anchoredPosition = HeroPosForStage(GetActivePilotStage());
        }

        // Hide minimap on very short screens so main map stays uncluttered
        if (minimapRootGo != null)
            minimapRootGo.SetActive(vh >= 1220f);

        UpdateMinimapViewportBox();
    }

    void UpdateMinimapViewportBox()
    {
        if (minimapViewportBox == null || minimapAreaRect == null || viewportRect == null) return;
        float contentW = contentRect.sizeDelta.x;
        float viewW = viewportRect.rect.width;
        if (contentW <= 1f || viewW <= 1f) return;

        float miniW = minimapAreaRect.rect.width;
        float miniH = minimapAreaRect.rect.height;
        float fracW = Mathf.Clamp01(viewW / contentW);
        float boxW = miniW * fracW;
        float norm = Mathf.Clamp01(scrollRect.horizontalNormalizedPosition);
        float boxX = norm * (miniW - boxW);

        minimapViewportBox.anchoredPosition = new Vector2(boxX, 0f);
        minimapViewportBox.sizeDelta = new Vector2(boxW, miniH);
    }

    public void JumpToMinimapNormalized(float normX)
    {
        if (isAnimatingTransition || contentRect == null || viewportRect == null) return;
        float contentW = contentRect.sizeDelta.x;
        float viewW = viewportRect.rect.width;
        float scrollable = contentW - viewW;
        if (scrollable <= 1f) return;

        float targetCenter = Mathf.Clamp01(normX) * contentW;
        float left = Mathf.Clamp(targetCenter - viewW * 0.5f, 0f, scrollable);
        scrollRect.StopMovement();
        scrollRect.horizontalNormalizedPosition = left / scrollable;
        UpdateMinimapViewportBox();
    }

    // ------------------------------------------------------------------------
    // UI BUILDERS
    // ------------------------------------------------------------------------

    void BuildUi()
    {
        rootRect = GetComponent<RectTransform>();
        if (rootRect == null) rootRect = gameObject.AddComponent<RectTransform>();
        Stretch(rootRect);

        var seaBg = MakeImage(transform, assets.square, SeaBackdrop);
        seaBg.raycastTarget = false;
        Stretch(seaBg.rectTransform);

        // Horizontal ScrollRect filling the whole map screen
        var scrollGo = new GameObject("MapScroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D));
        scrollGo.transform.SetParent(transform, false);
        viewportRect = scrollGo.GetComponent<RectTransform>();
        Stretch(viewportRect);

        scrollRect = scrollGo.GetComponent<ScrollRect>();
        scrollRect.viewport = viewportRect;
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.elasticity = 0.08f;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.12f;

        var contentGo = new GameObject("MapContent", typeof(RectTransform));
        contentGo.transform.SetParent(viewportRect, false);
        contentRect = contentGo.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(0f, 1f);
        contentRect.pivot = new Vector2(0f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(canvasW, canvasH);
        scrollRect.content = contentRect;

        // 3 Java map tiles placed edge-to-edge (1440x1920 each)
        float tileW = canvasW / 3f;
        for (int i = 0; i < 3; i++)
        {
            Sprite sp = (assets.mapTiles != null && i < assets.mapTiles.Length) ? assets.mapTiles[i] : assets.square;
            var img = MakeImage(contentRect, sp, Color.white);
            img.name = "JavaTile_" + (i + 1);
            img.raycastTarget = true; // allows dragging anywhere on the map
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(i * tileW, 0f);
            rt.sizeDelta = new Vector2(tileW + 1f, canvasH);
            tileRects[i] = rt;
        }

        // Nodes layer
        nodesLayer = new GameObject("NodesLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        nodesLayer.SetParent(contentRect, false);
        nodesLayer.anchorMin = new Vector2(0f, 1f);
        nodesLayer.anchorMax = new Vector2(0f, 1f);
        nodesLayer.pivot = new Vector2(0f, 1f);
        nodesLayer.anchoredPosition = Vector2.zero;
        nodesLayer.sizeDelta = Vector2.zero;

        // Characters layer (above nodes so Hero & Enemies stand cleanly on top)
        charsLayer = new GameObject("CharactersLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        charsLayer.SetParent(contentRect, false);
        charsLayer.anchorMin = new Vector2(0f, 1f);
        charsLayer.anchorMax = new Vector2(0f, 1f);
        charsLayer.pivot = new Vector2(0f, 1f);
        charsLayer.anchoredPosition = Vector2.zero;
        charsLayer.sizeDelta = Vector2.zero;

        BuildAllNodes();
        BuildMapCharacters();
        BuildTopOverlay();
        BuildBottomHudAndMinimap();
        BuildToast();
        BuildMapPausePanel();
    }

    void BuildAllNodes()
    {
        if (mapData == null || mapData.nodes == null) return;
        foreach (var d in mapData.nodes)
        {
            bool isPilot = d.pilot_stage > 0;
            bool isBoss = d.pilot_stage == 3;
            float discSize = isBoss ? 124f : (isPilot ? 104f : 66f);

            var root = new GameObject("Node_" + d.id, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(nodesLayer, false);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(discSize, discSize);
            root.anchoredPosition = new Vector2(d.px[0], -d.px[1]);

            // Pulsing gold aura ring for active pilot node
            var pulse = MakeImage(root, assets.circle, GoldPaper);
            pulse.raycastTarget = false;
            Place(pulse.rectTransform, 0f, 0f, discSize + 30f, discSize + 30f);
            pulse.gameObject.SetActive(false);

            // Drop shadow
            var shadow = MakeImage(root, assets.circle, PaperShadow);
            shadow.raycastTarget = false;
            Place(shadow.rectTransform, 4f, -7f, discSize, discSize);

            // Brown cut border
            var border = MakeImage(root, assets.circle, PaperBorder);
            border.raycastTarget = false;
            Place(border.rectTransform, 0f, 0f, discSize, discSize);

            // Disc face
            var fill = MakeImage(root, assets.circle, isPilot ? PaperCard : PaperLocked);
            Place(fill.rectTransform, 0f, 0f, discSize - 10f, discSize - 10f);

            // Number / BOS text
            var numTxt = MakeText(fill.transform, isBoss ? "BOS" : (isPilot ? d.pilot_stage.ToString() : ""), isBoss ? 36 : 42, PaperInk, true);
            Stretch(numTxt.rectTransform);
            numTxt.gameObject.SetActive(false);

            // Brass padlock icon (locked)
            var lockImg = MakeImage(fill.transform, assets.padlock, Color.white);
            lockImg.raycastTarget = false;
            lockImg.preserveAspect = true;
            float lockSize = isPilot ? 46f : 34f;
            Place(lockImg.rectTransform, 0f, 0f, lockSize, lockSize);

            // Paper checkmark icon (completed)
            var checkImg = MakeImage(fill.transform, checkIconSprite, Color.white);
            checkImg.raycastTarget = false;
            checkImg.preserveAspect = true;
            Place(checkImg.rectTransform, 0f, 0f, 54f, 54f);
            checkImg.gameObject.SetActive(false);

            // Place-name paper tag beneath disc (matching mockup)
            int fontSize = isPilot ? 29 : 21;
            float tagH = isPilot ? 54f : 42f;
            float approxW = Mathf.Clamp(d.name.Length * (isPilot ? 16.5f : 12.2f) + (isPilot ? 44f : 30f), isPilot ? 180f : 124f, 340f);
            float tagY = -(discSize * 0.5f + tagH * 0.5f + 10f);
            var tagBox = MakePaperBox(root, isPilot ? PaperCard : PaperCardAlt, 10f, 3f, -5f);
            tagBox.raycastTarget = false;
            Place(tagBox.transform.parent.GetComponent<RectTransform>(), 0f, tagY, approxW, tagH);
            var tagTxt = MakeText(tagBox.transform, d.name, fontSize, isPilot ? PaperInk : PaperInkSoft, true);
            Stretch(tagTxt.rectTransform, 8f);

            // Click button on disc
            var btn = root.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = fill;

            var nv = new NodeView
            {
                data = d,
                root = root,
                pulseRing = pulse,
                fill = fill,
                numText = numTxt,
                lockIcon = lockImg,
                checkIcon = checkImg,
                button = btn,
            };
            btn.onClick.AddListener(() => OnNodeClicked(nv));
            nodeViews.Add(nv);
            if (isPilot) pilotNodeByStage[d.pilot_stage] = nv;
        }
    }

    void BuildMapCharacters()
    {
        GameObject[] enemyPrefabs = { assets.tuyulPrefab, assets.genderuwoPrefab, assets.butoPrefab };
        for (int i = 0; i < 3; i++)
        {
            if (enemyPrefabs[i] == null) continue;
            var go = Instantiate(enemyPrefabs[i], charsLayer);
            go.name = "MapEnemy_" + (i + 1);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            var p = go.GetComponent<PaperPuppet>();
            if (p != null) { p.EnsureHierarchy(); p.ResetToStandby(); }
            enemyPuppets[i] = p;
        }

        if (assets.heroPrefab != null)
        {
            var go = Instantiate(assets.heroPrefab, charsLayer);
            go.name = "MapHero_Jaka";
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0f);
            heroPuppet = go.GetComponent<PaperPuppet>();
            if (heroPuppet != null) { heroPuppet.EnsureHierarchy(); heroPuppet.ResetToStandby(); }
        }
    }

    void BuildTopOverlay()
    {
        // Top fixed paper ribbon: "Bab 1: Tanah Jawa"
        var ribbonRoot = new GameObject("MapTitleRibbon", typeof(RectTransform)).GetComponent<RectTransform>();
        ribbonRoot.SetParent(transform, false);
        ribbonRoot.anchorMin = new Vector2(0.5f, 1f);
        ribbonRoot.anchorMax = new Vector2(0.5f, 1f);
        ribbonRoot.pivot = new Vector2(0.5f, 0.5f);
        ribbonRoot.anchoredPosition = new Vector2(-24f, -84f);
        ribbonRoot.sizeDelta = new Vector2(670f, 106f);

        float tailW = 72f, tailH = 82f;
        var tailLSh = MakeImage(ribbonRoot, assets.ribbonTailL, PaperShadow);
        tailLSh.raycastTarget = false;
        Place(tailLSh.rectTransform, -335f - tailW * 0.25f + 4f, -10f, tailW, tailH);
        var tailL = MakeImage(ribbonRoot, assets.ribbonTailL, RibbonTailRed);
        tailL.raycastTarget = false;
        Place(tailL.rectTransform, -335f - tailW * 0.25f, -4f, tailW, tailH);

        var tailRSh = MakeImage(ribbonRoot, assets.ribbonTailR, PaperShadow);
        tailRSh.raycastTarget = false;
        Place(tailRSh.rectTransform, 335f + tailW * 0.25f + 4f, -10f, tailW, tailH);
        var tailR = MakeImage(ribbonRoot, assets.ribbonTailR, RibbonTailRed);
        tailR.raycastTarget = false;
        Place(tailR.rectTransform, 335f + tailW * 0.25f, -4f, tailW, tailH);

        var body = MakePaperBox(ribbonRoot, PaperCard, 12f, 5f, -8f);
        body.raycastTarget = false;
        Stretch(body.transform.parent.GetComponent<RectTransform>());
        var titleTxt = MakeText(body.transform, "Bab 1: Tanah Jawa", 46, PaperInk, true);
        Stretch(titleTxt.rectTransform, 10f);

        // Top-right paper menu (pause) button
        var menuBtn = MakeFixedPaperButton(transform, "", new Vector2(1f, 1f), new Vector2(-68f, -84f), 96f, 96f, MenuBtnFill, PaperInk, 36, () => SetPauseOpen(true));
        var face = menuBtn.transform.Find("Face");
        for (int i = -1; i <= 1; i++)
        {
            var line = MakeImage(face != null ? face : menuBtn.transform, assets.square, PaperInk);
            line.raycastTarget = false;
            Place(line.rectTransform, 0f, i * 16f, 42f, 7f);
        }
    }

    void BuildBottomHudAndMinimap()
    {
        // 1. Minimap frame above the bottom HUD strip (760 x 338 = exact 4320:1920 ratio)
        var miniWrap = MakePaperBox(transform, PaperCard, 14f, 6f, -9f);
        var miniWrapRt = miniWrap.transform.parent.GetComponent<RectTransform>();
        miniWrapRt.name = "MinimapRoot";
        miniWrapRt.anchorMin = new Vector2(0.5f, 0f);
        miniWrapRt.anchorMax = new Vector2(0.5f, 0f);
        miniWrapRt.pivot = new Vector2(0.5f, 0f);
        miniWrapRt.anchoredPosition = new Vector2(0f, 130f);
        miniWrapRt.sizeDelta = new Vector2(776f, 354f);
        minimapRootGo = miniWrapRt.gameObject;

        var areaGo = new GameObject("MinimapArea", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
        areaGo.transform.SetParent(miniWrap.transform, false);
        var areaImg = areaGo.GetComponent<Image>();
        areaImg.color = SeaBackdrop;
        minimapAreaRect = areaGo.GetComponent<RectTransform>();
        Stretch(minimapAreaRect, 8f);

        var touch = areaGo.AddComponent<MapMinimapTouch>();
        touch.owner = this;
        touch.area = minimapAreaRect;

        // 3 scaled Java tiles inside minimap
        for (int i = 0; i < 3; i++)
        {
            Sprite sp = (assets.mapTiles != null && i < assets.mapTiles.Length) ? assets.mapTiles[i] : assets.square;
            var img = MakeImage(minimapAreaRect, sp, Color.white);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(i / 3f, 0f);
            rt.anchorMax = new Vector2((i + 1) / 3f, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // Small markers for the 3 pilot nodes on minimap
        if (mapData != null && mapData.nodes != null)
        {
            foreach (var d in mapData.nodes)
            {
                if (d.pilot_stage <= 0 || d.pilot_stage > 3) continue;
                var dotBorder = MakeImage(minimapAreaRect, assets.circle, PaperBorder);
                dotBorder.raycastTarget = false;
                var drt = dotBorder.rectTransform;
                float u = d.px[0] / canvasW;
                float v = 1f - (d.px[1] / canvasH);
                drt.anchorMin = drt.anchorMax = new Vector2(u, v);
                drt.anchoredPosition = Vector2.zero;
                float sz = d.pilot_stage == 3 ? 20f : 16f;
                drt.sizeDelta = new Vector2(sz, sz);

                var dot = MakeImage(dotBorder.transform, assets.circle, d.pilot_stage == 3 ? BossRed : PaperCard);
                dot.raycastTarget = false;
                Place(dot.rectTransform, 0f, 0f, sz - 4f, sz - 4f);
                minimapPilotDots[d.pilot_stage - 1] = dot;
            }
        }

        // Red viewport rectangle on minimap (4 thin edges)
        var boxGo = new GameObject("ViewportBox", typeof(RectTransform));
        boxGo.transform.SetParent(minimapAreaRect, false);
        minimapViewportBox = boxGo.GetComponent<RectTransform>();
        minimapViewportBox.anchorMin = new Vector2(0f, 0f);
        minimapViewportBox.anchorMax = new Vector2(0f, 0f);
        minimapViewportBox.pivot = new Vector2(0f, 0f);
        minimapViewportBox.anchoredPosition = Vector2.zero;
        minimapViewportBox.sizeDelta = new Vector2(190f, 338f);
        AddOutlineEdges(minimapViewportBox, BossRed, 5f);

        // 2. Bottom Run Status HUD (Jaka HP + 3 Pusaka slots)
        var hudBox = MakePaperBox(transform, PaperCard, 16f, 5f, -7f);
        var hudRt = hudBox.transform.parent.GetComponent<RectTransform>();
        hudRt.name = "MapRunHud";
        hudRt.anchorMin = new Vector2(0.5f, 0f);
        hudRt.anchorMax = new Vector2(0.5f, 0f);
        hudRt.pivot = new Vector2(0.5f, 0f);
        hudRt.anchoredPosition = new Vector2(0f, 22f);
        hudRt.sizeDelta = new Vector2(1024f, 92f);

        var hlg = hudBox.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(20, 18, 12, 12);
        hlg.spacing = 16f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        // Left: Jaka HP column (fixed width so the 3 pusaka slots have plenty of room)
        var hpCol = new GameObject("HudHpCol", typeof(RectTransform));
        hpCol.transform.SetParent(hudBox.transform, false);
        var hpLe = hpCol.AddComponent<LayoutElement>();
        hpLe.minWidth = 310f;
        hpLe.preferredWidth = 310f;
        hpLe.flexibleWidth = 0f;
        var hpV = hpCol.AddComponent<VerticalLayoutGroup>();
        hpV.spacing = 5f;
        hpV.childControlWidth = true;
        hpV.childControlHeight = true;

        hudHpText = MakeText(hpCol.transform, "JEK 100/100", 26, HeroHpText, true);
        hudHpText.alignment = TextAnchor.MiddleLeft;
        hudHpText.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

        var track = MakeSlicedPaper(hpCol.transform, assets.paperBar, HpTrackDark, 10f);
        track.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
        hudHpFill = MakeSlicedPaper(track.transform, assets.paperBar, HeroHpFill, 8f);
        hudHpFill.rectTransform.anchorMin = Vector2.zero;
        hudHpFill.rectTransform.anchorMax = Vector2.one;
        hudHpFill.rectTransform.offsetMin = new Vector2(3f, 3f);
        hudHpFill.rectTransform.offsetMax = new Vector2(-3f, -3f);

        // Right: 3 compact Pusaka slots
        var pusakaWrap = new GameObject("HudPusakaSlots", typeof(RectTransform));
        pusakaWrap.transform.SetParent(hudBox.transform, false);
        var pwLe = pusakaWrap.AddComponent<LayoutElement>();
        pwLe.minWidth = 620f;
        pwLe.flexibleWidth = 1f;
        var pH = pusakaWrap.AddComponent<HorizontalLayoutGroup>();
        pH.spacing = 10f;
        pH.childControlWidth = true;
        pH.childControlHeight = true;
        pH.childForceExpandWidth = true;

        for (int i = 0; i < Battle.MaxPusaka; i++)
        {
            var slotRoot = new GameObject("HudPusaka_" + i, typeof(RectTransform));
            slotRoot.transform.SetParent(pusakaWrap.transform, false);
            slotRoot.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var empty = MakeImage(slotRoot.transform, assets.dashedSlot, PaperBorder);
            empty.raycastTarget = false;
            Stretch(empty.rectTransform);
            var eLbl = MakeText(empty.transform, $"Slot {i + 1}", 20, PaperInkSoft, true);
            Stretch(eLbl.rectTransform);
            hudSlotEmpty[i] = empty.gameObject;

            var filled = MakePaperBox(slotRoot.transform, PaperCardAlt, 12f, 2f, -4f);
            var fRoot = filled.transform.parent.gameObject;
            Stretch(fRoot.GetComponent<RectTransform>());
            var btn = fRoot.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = filled;
            int idx = i;
            btn.onClick.AddListener(() => OnHudPusakaTap(idx));

            var fh = filled.gameObject.AddComponent<HorizontalLayoutGroup>();
            fh.padding = new RectOffset(8, 8, 4, 4);
            fh.spacing = 6f;
            fh.childAlignment = TextAnchor.MiddleLeft;
            fh.childControlWidth = true;
            fh.childControlHeight = true;
            fh.childForceExpandWidth = false;

            var icon = MakeImage(filled.transform, assets.square, Color.white);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            var ile = icon.gameObject.AddComponent<LayoutElement>();
            ile.preferredWidth = 38f;
            ile.preferredHeight = 38f;
            hudSlotIcons[i] = icon;

            var nameTxt = MakeText(filled.transform, "", 22, PaperInk, true);
            nameTxt.alignment = TextAnchor.MiddleLeft;
            nameTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            hudSlotNames[i] = nameTxt;

            fRoot.SetActive(false);
            hudSlotFilled[i] = fRoot;
        }
    }

    void BuildToast()
    {
        var box = MakePaperBox(transform, PaperCard, 16f, 5f, -7f);
        box.raycastTarget = false;
        toastRect = box.transform.parent.GetComponent<RectTransform>();
        toastGo = toastRect.gameObject;
        toastGo.name = "MapToast";
        toastRect.anchorMin = new Vector2(0.5f, 1f);
        toastRect.anchorMax = new Vector2(0.5f, 1f);
        toastRect.pivot = new Vector2(0.5f, 0.5f);
        toastRect.anchoredPosition = new Vector2(0f, -184f);
        toastRect.sizeDelta = new Vector2(680f, 70f);

        toastText = MakeText(box.transform, "Segera hadir", 28, PaperInk, true);
        Stretch(toastText.rectTransform, 14f);
        toastGo.SetActive(false);
    }

    void BuildMapPausePanel()
    {
        mapPausePanel = MakeImage(transform, assets.square, new Color(0.16f, 0.10f, 0.06f, 0.72f)).gameObject;
        mapPausePanel.name = "MapPausePanel";
        Stretch(mapPausePanel.GetComponent<RectTransform>());

        var card = MakePaperBox(mapPausePanel.transform, PaperCard, 24f, 8f, -11f);
        Place(card.transform.parent.GetComponent<RectTransform>(), 0f, 0f, 760f, 650f);

        var title = MakeText(card.transform, "Menu Peta", 62, PaperInk, true);
        Place(title.rectTransform, 0f, 215f, 680f, 92f);

        MakeFixedPaperButton(card.transform, "Lanjut", new Vector2(0.5f, 0.5f), new Vector2(0f, 75f), 520f, 112f, AttackBtnFill, PaperCard, 44, () => SetPauseOpen(false));
        MakeFixedPaperButton(card.transform, "Ulang run", new Vector2(0.5f, 0.5f), new Vector2(0f, -65f), 520f, 112f, ShuffleBtnFill, PaperCard, 42, () => { SetPauseOpen(false); onRestartRun?.Invoke(); });
        MakeFixedPaperButton(card.transform, "Ke Judul", new Vector2(0.5f, 0.5f), new Vector2(0f, -205f), 520f, 112f, DangerBtnFill, PaperCard, 42, () => { SetPauseOpen(false); onBackToTitle?.Invoke(); });

        mapPausePanel.SetActive(false);
    }

    void AddOutlineEdges(RectTransform parent, Color col, float thickness)
    {
        // Top, Bottom, Left, Right strips
        MakeEdge(parent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -thickness), Vector2.zero, col);
        MakeEdge(parent, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, thickness), col);
        MakeEdge(parent, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(thickness, 0f), col);
        MakeEdge(parent, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-thickness, 0f), Vector2.zero, col);
    }

    void MakeEdge(RectTransform parent, Vector2 minA, Vector2 maxA, Vector2 offMin, Vector2 offMax, Color col)
    {
        var img = MakeImage(parent, assets.square, col);
        img.raycastTarget = false;
        var rt = img.rectTransform;
        rt.anchorMin = minA;
        rt.anchorMax = maxA;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
    }

    Button MakeFixedPaperButton(Transform parent, string label, Vector2 anchor, Vector2 pos, float w, float h, Color fill, Color textCol, int fontSize, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("MapBtn_" + (string.IsNullOrEmpty(label) ? "Icon" : label), typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(w, h);

        Vector2 shOff = new Vector2(5f, -8f);
        var shadow = MakeSlicedPaper(go.transform, assets.paperCardFlat, PaperShadowStrong, 18f);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = shOff;
        sRt.offsetMax = shOff;

        var face = MakeSlicedPaper(go.transform, assets.paperCard, fill, 18f);
        face.name = "Face";
        Stretch(face.rectTransform);

        var b = go.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.targetGraphic = face;
        b.onClick.AddListener(onClick);

        var press = go.AddComponent<PaperButtonPress>();
        press.faceRect = face.rectTransform;
        press.shadowRect = sRt;
        press.restShadowOffset = shOff;
        press.pressedFaceShift = shOff * 0.55f;

        if (!string.IsNullOrEmpty(label))
        {
            var txt = MakeText(face.rectTransform, label, fontSize, textCol, true);
            Stretch(txt.rectTransform);
        }
        return b;
    }

    Image MakePaperBox(Transform parent, Color fill, float radius, float shX, float shY)
    {
        var wrap = new GameObject("PaperCard", typeof(RectTransform));
        wrap.transform.SetParent(parent, false);

        var shadow = MakeSlicedPaper(wrap.transform, assets.paperCardFlat, PaperShadow, radius);
        shadow.raycastTarget = false;
        var sRt = shadow.rectTransform;
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(shX, shY);
        sRt.offsetMax = new Vector2(shX, shY);

        var face = MakeSlicedPaper(wrap.transform, assets.paperCard, fill, radius);
        face.name = "Face";
        Stretch(face.rectTransform);
        return face;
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
        t.font = bold ? assets.fontBold : assets.fontRegular;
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

    internal static Sprite MakeCheckPaperSprite(int n)
    {
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color fill = Hex(0xf8f1e2), edge = Hex(0x3a2414);
        Vector2 a = new Vector2(0.20f, 0.48f);
        Vector2 b = new Vector2(0.42f, 0.25f);
        Vector2 c = new Vector2(0.82f, 0.72f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2(x / (float)(n - 1), y / (float)(n - 1));
                float d = Mathf.Min(DistSeg(p, a, b), DistSeg(p, b, c));
                if (d < 0.085f) tex.SetPixel(x, y, fill);
                else if (d < 0.130f) tex.SetPixel(x, y, edge);
                else tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static float DistSeg(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }
}

public class MapMinimapTouch : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public MapScreen owner;
    public RectTransform area;

    public void OnPointerDown(PointerEventData eventData) => Forward(eventData);
    public void OnDrag(PointerEventData eventData) => Forward(eventData);

    void Forward(PointerEventData e)
    {
        if (owner == null || area == null) return;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out var local))
        {
            float w = area.rect.width;
            if (w <= 1f) return;
            float normX = (local.x - area.rect.xMin) / w;
            owner.JumpToMinimapNormalized(normX);
        }
    }
}
