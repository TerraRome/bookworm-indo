using UnityEngine;
using UnityEngine.UI;

// Komponen karakter gaya kertas (die-cut cardstock): ganti 5 pose dengan "kedip" kartu,
// bayangan kertas di belakang (+6, -8 px, #5a3a1e 35%), bayangan elips tanah, dan animasi tanpa alokasi di Update.
public class PaperPuppet : MonoBehaviour
{
    public enum Pose { Standby, Serang, Kena, Jurus, Kalah }

    static readonly Color PaperShadowColor = new Color(90f / 255f, 58f / 255f, 30f / 255f, 0.35f);
    static readonly Color GroundShadowColor = new Color(90f / 255f, 58f / 255f, 30f / 255f, 0.28f);
    static readonly Vector2 PaperShadowOffset = new Vector2(6f, -8f);
    static readonly Color[] ScrapPalette =
    {
        new Color(0.96f, 0.92f, 0.84f, 1f),
        new Color(0.89f, 0.80f, 0.65f, 1f),
        new Color(0.95f, 0.84f, 0.52f, 1f),
        new Color(0.86f, 0.56f, 0.44f, 1f),
    };

    [Header("5 Pose Sprites")]
    public Sprite standby;
    public Sprite serang;
    public Sprite kena;
    public Sprite jurus;
    public Sprite kalah;

    [Header("Display & Layout")]
    public Vector2 displaySize = new Vector2(260f, 260f);
    public float groundShadowWidth = 170f;
    public float groundShadowHeight = 32f;
    public float facingSign = 1f; // +1 untuk Hero (hadap kanan), -1 untuk Musuh (hadap kiri)

    [Header("Scene Refs (auto-wired by prefab)")]
    public RectTransform visualRoot;
    public Image spriteImage;
    public Image paperShadowImage;
    public Image groundShadowImage;

    CanvasGroup canvasGroup;
    Pose currentPose = Pose.Standby;
    Pose baseIdlePose = Pose.Standby;

    // Timers (all primitive floats — zero allocations in Update)
    float swapFlipT = -1f;
    float attackT = -1f;
    float attackDir = 1f;
    float hitT = -1f;
    float hitDir = 1f;
    bool hitLight;
    float hitKnockbackPx = 24f;
    Color baseTint = Color.white;
    Color hitFlashCol = new Color(1f, 0.92f, 0.85f, 1f);
    float specialT = -1f;
    float defeatT = -1f;
    bool defeated;
    float runOffT = -1f;
    float runOffDur = 0.8f;
    bool runningOff;
    float idlePhase;

    // Pre-allocated pool of 4 paper scraps for Hit() burst (zero runtime Instantiate/GC!)
    const int ScrapCount = 4;
    readonly Image[] scrapImgs = new Image[ScrapCount];
    readonly RectTransform[] scrapRts = new RectTransform[ScrapCount];
    readonly Vector2[] scrapStart = new Vector2[ScrapCount];
    readonly Vector2[] scrapVel = new Vector2[ScrapCount];
    readonly float[] scrapSpin = new float[ScrapCount];
    readonly float[] scrapLife = new float[ScrapCount];
    readonly float[] scrapMaxLife = new float[ScrapCount];
    static Sprite cachedOvalSprite;
    static Sprite cachedScrapSprite;

    void Awake()
    {
        idlePhase = Random.Range(0f, Mathf.PI * 2f);
        EnsureHierarchy();
        ApplyPoseImmediate(Pose.Standby);
    }

    public void EnsureHierarchy()
    {
        var rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = displaySize;
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (groundShadowImage == null)
        {
            var t = transform.Find("GroundShadow");
            if (t != null) groundShadowImage = t.GetComponent<Image>();
        }
        if (groundShadowImage == null)
        {
            var gGo = new GameObject("GroundShadow", typeof(RectTransform), typeof(Image));
            gGo.transform.SetParent(transform, false);
            gGo.transform.SetAsFirstSibling();
            groundShadowImage = gGo.GetComponent<Image>();
            groundShadowImage.raycastTarget = false;
        }
        if (cachedOvalSprite == null) cachedOvalSprite = MakeSoftOvalSprite(64, 24);
        groundShadowImage.sprite = cachedOvalSprite;
        groundShadowImage.color = GroundShadowColor;
        var grt = groundShadowImage.rectTransform;
        grt.anchorMin = grt.anchorMax = new Vector2(0.5f, 0f);
        grt.pivot = new Vector2(0.5f, 0.5f);
        grt.anchoredPosition = new Vector2(0f, 4f);
        grt.sizeDelta = new Vector2(groundShadowWidth, groundShadowHeight);

        if (visualRoot == null)
        {
            var t = transform.Find("VisualRoot");
            if (t != null) visualRoot = t.GetComponent<RectTransform>();
        }
        if (visualRoot == null)
        {
            var vGo = new GameObject("VisualRoot", typeof(RectTransform));
            vGo.transform.SetParent(transform, false);
            visualRoot = vGo.GetComponent<RectTransform>();
        }
        visualRoot.anchorMin = visualRoot.anchorMax = new Vector2(0.5f, 0f);
        visualRoot.pivot = new Vector2(0.5f, 0f);
        visualRoot.anchoredPosition = Vector2.zero;
        visualRoot.sizeDelta = displaySize;

        if (paperShadowImage == null)
        {
            var t = visualRoot.Find("PaperShadow");
            if (t != null) paperShadowImage = t.GetComponent<Image>();
        }
        if (paperShadowImage == null)
        {
            var sGo = new GameObject("PaperShadow", typeof(RectTransform), typeof(Image));
            sGo.transform.SetParent(visualRoot, false);
            paperShadowImage = sGo.GetComponent<Image>();
            paperShadowImage.raycastTarget = false;
        }
        paperShadowImage.color = PaperShadowColor;
        paperShadowImage.preserveAspect = true;
        var srt = paperShadowImage.rectTransform;
        srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0f);
        srt.pivot = new Vector2(0.5f, 0f);
        srt.anchoredPosition = PaperShadowOffset;
        srt.sizeDelta = displaySize;

        if (spriteImage == null)
        {
            var t = visualRoot.Find("SpriteImage");
            if (t != null) spriteImage = t.GetComponent<Image>();
        }
        if (spriteImage == null)
        {
            var iGo = new GameObject("SpriteImage", typeof(RectTransform), typeof(Image));
            iGo.transform.SetParent(visualRoot, false);
            spriteImage = iGo.GetComponent<Image>();
            spriteImage.raycastTarget = false;
        }
        spriteImage.color = Color.white;
        spriteImage.preserveAspect = true;
        var irt = spriteImage.rectTransform;
        irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0f);
        irt.pivot = new Vector2(0.5f, 0f);
        irt.anchoredPosition = Vector2.zero;
        irt.sizeDelta = displaySize;

        // Pre-allocate 4 paper scraps once (active only while flying)
        if (Application.isPlaying && scrapImgs[0] == null)
        {
            if (cachedScrapSprite == null) cachedScrapSprite = MakePaperScrapSprite(24, 18);
            for (int i = 0; i < ScrapCount; i++)
            {
                var scGo = new GameObject("PaperScrap_" + i, typeof(RectTransform), typeof(Image));
                scGo.transform.SetParent(transform, false);
                var img = scGo.GetComponent<Image>();
                img.sprite = cachedScrapSprite;
                img.color = ScrapPalette[i % ScrapPalette.Length];
                img.raycastTarget = false;
                var scRt = img.rectTransform;
                scRt.anchorMin = scRt.anchorMax = new Vector2(0.5f, 0f);
                scRt.sizeDelta = new Vector2(18f, 13f);
                scGo.SetActive(false);
                scrapImgs[i] = img;
                scrapRts[i] = scRt;
                scrapLife[i] = -1f;
            }
        }
    }

    public Sprite GetSprite(Pose pose) => pose switch
    {
        Pose.Serang => serang != null ? serang : standby,
        Pose.Kena => kena != null ? kena : standby,
        Pose.Jurus => jurus != null ? jurus : standby,
        Pose.Kalah => kalah != null ? kalah : standby,
        _ => standby,
    };

    public void SetPose(Pose pose, bool withPaperFlip = true)
    {
        if (currentPose == pose && spriteImage != null && spriteImage.sprite == GetSprite(pose))
            return;
        ApplyPoseImmediate(pose);
        if (withPaperFlip) swapFlipT = 0f;
    }

    void ApplyPoseImmediate(Pose pose)
    {
        currentPose = pose;
        Sprite sp = GetSprite(pose);
        if (spriteImage != null) spriteImage.sprite = sp;
        if (paperShadowImage != null) paperShadowImage.sprite = sp;
    }

    public void SetTelegraphPose(bool active)
    {
        baseIdlePose = active ? Pose.Jurus : Pose.Standby;
        if (!defeated && attackT < 0f && hitT < 0f && specialT < 0f)
            SetPose(baseIdlePose, true);
    }

    public void SetBaseTint(Color tint)
    {
        baseTint = tint;
        if (spriteImage != null && hitT < 0f && !runningOff)
            spriteImage.color = baseTint;
    }

    public void ResetToStandby()
    {
        defeated = false;
        defeatT = -1f;
        runningOff = false;
        runOffT = -1f;
        attackT = -1f;
        hitT = -1f;
        specialT = -1f;
        swapFlipT = -1f;
        baseIdlePose = Pose.Standby;
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        if (visualRoot != null)
        {
            visualRoot.anchoredPosition = Vector2.zero;
            visualRoot.localScale = Vector3.one;
            visualRoot.localRotation = Quaternion.identity;
        }
        if (groundShadowImage != null) groundShadowImage.color = GroundShadowColor;
        if (spriteImage != null) spriteImage.color = baseTint;
        ApplyPoseImmediate(Pose.Standby);
    }

    // Pose serang 0,35 detik + maju sedikit, lalu standby.
    public void Attack()
    {
        if (defeated || runningOff) return;
        attackDir = facingSign;
        attackT = 0f;
        specialT = -1f;
        SetPose(Pose.Serang, true);
    }

    // Pose kena + gepeng singkat + goyang + serpihan kertas kecil terbang, lalu standby.
    public void Hit(bool light = false, float knockbackPx = 24f, Color? flashColor = null)
    {
        if (defeated || runningOff) return;
        hitDir = -facingSign;
        hitLight = light;
        hitKnockbackPx = knockbackPx;
        hitFlashCol = flashColor ?? new Color(1f, 0.92f, 0.85f, 1f);
        hitT = 0f;
        SetPose(Pose.Kena, true);
        SpawnPaperScraps(light ? 2 : ScrapCount);
    }

    // Pose standby cerah (placeholder 05_bebas), lompat gembira lalu berlari keluar layar ke kanan (~0,8 dtk).
    public void RunOff(float duration = 0.8f)
    {
        defeated = false;
        defeatT = -1f;
        attackT = -1f;
        hitT = -1f;
        specialT = -1f;
        runningOff = true;
        runOffT = 0f;
        runOffDur = Mathf.Max(0.3f, duration);
        baseIdlePose = Pose.Standby;
        baseTint = Color.white;
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        if (spriteImage != null) spriteImage.color = Color.white;
        SetPose(Pose.Standby, true);
    }

    // Pose jurus: dipanggil saat jurus musuh terjadi (hold=false -> 0.55s) atau ditahan (hold=true, mis. menang / telegraph).
    public void Special(bool hold = false)
    {
        if (defeated) return;
        if (hold)
        {
            baseIdlePose = Pose.Jurus;
            specialT = -1f;
            SetPose(Pose.Jurus, true);
        }
        else
        {
            specialT = 0f;
            SetPose(Pose.Jurus, true);
        }
    }

    // Pose kalah, lalu jatuh rebah seperti kartu kertas dan memudar.
    public void Defeat(bool stayVisibleSeated = false)
    {
        defeated = true;
        attackT = -1f;
        hitT = -1f;
        specialT = -1f;
        SetPose(Pose.Kalah, true);
        defeatT = stayVisibleSeated ? -1f : 0f;
        if (stayVisibleSeated && visualRoot != null)
        {
            visualRoot.localRotation = Quaternion.identity;
            visualRoot.localScale = Vector3.one;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }
    }

    void SpawnPaperScraps(int maxCount = ScrapCount)
    {
        if (!Application.isPlaying) return;
        int minC = Mathf.Min(maxCount, maxCount <= 2 ? 1 : 3);
        int count = Random.Range(minC, Mathf.Min(maxCount, ScrapCount) + 1);
        float h = displaySize.y;
        for (int i = 0; i < count; i++)
        {
            if (scrapImgs[i] == null) continue;
            scrapImgs[i].gameObject.SetActive(true);
            scrapImgs[i].color = ScrapPalette[i % ScrapPalette.Length];
            scrapStart[i] = new Vector2(Random.Range(-28f, 28f), h * Random.Range(0.45f, 0.72f));
            float vx = (hitDir * Random.Range(55f, 150f)) + Random.Range(-45f, 45f);
            float vy = Random.Range(110f, 220f);
            scrapVel[i] = new Vector2(vx, vy);
            scrapSpin[i] = Random.Range(-360f, 360f);
            scrapMaxLife[i] = Random.Range(0.42f, 0.58f);
            scrapLife[i] = 0f;
            scrapRts[i].anchoredPosition = scrapStart[i];
            scrapRts[i].localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
    }

    void Update()
    {
        if (visualRoot == null) return;
        float dt = Time.deltaTime;
        UpdateScraps(dt);

        // RunOff (hewan bebas): lompat kecil gembira lalu berlari keluar layar ke kanan (~0.8 dtk)
        if (runningOff)
        {
            runOffT += dt;
            float u = Mathf.Clamp01(runOffT / runOffDur);
            if (u < 0.28f)
            {
                float hu = u / 0.28f;
                float hop = Mathf.Sin(hu * Mathf.PI);
                visualRoot.anchoredPosition = new Vector2(0f, hop * 46f);
                visualRoot.localScale = new Vector3(1f - 0.06f * hop, 1f + 0.08f * hop, 1f);
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(hu * Mathf.PI * 2f) * 6f);
                if (canvasGroup != null) canvasGroup.alpha = 1f;
            }
            else
            {
                float ru = (u - 0.28f) / 0.72f;
                float ease = ru * ru;
                float runX = Mathf.Lerp(0f, 560f, ease);
                float bounceY = Mathf.Abs(Mathf.Sin(ru * Mathf.PI * 4.5f)) * 28f;
                visualRoot.anchoredPosition = new Vector2(runX, bounceY);
                visualRoot.localScale = new Vector3(1f, 1f + 0.04f * Mathf.Sin(ru * Mathf.PI * 9f), 1f);
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, -8f + Mathf.Sin(ru * Mathf.PI * 9f) * 4f);
                if (canvasGroup != null)
                    canvasGroup.alpha = ru < 0.68f ? 1f : Mathf.Lerp(1f, 0f, (ru - 0.68f) / 0.32f);
            }
            return;
        }

        // Defeat fall-flat animation (0.36s pose kalah -> 0.42s rebah seperti kartu + memudar)
        if (defeated)
        {
            if (defeatT >= 0f)
            {
                defeatT += dt;
                if (defeatT < 0.36f)
                {
                    float w = Mathf.Sin(defeatT * 42f) * (1f - defeatT / 0.36f) * 6f;
                    visualRoot.localRotation = Quaternion.Euler(0f, 0f, w);
                    visualRoot.localScale = Vector3.one;
                }
                else
                {
                    float k = Mathf.Clamp01((defeatT - 0.36f) / 0.44f);
                    float ease = k * k;
                    visualRoot.localRotation = Quaternion.Euler(ease * 84f, 0f, 0f);
                    visualRoot.localScale = new Vector3(1f, Mathf.Lerp(1f, 0.08f, ease), 1f);
                    if (canvasGroup != null) canvasGroup.alpha = Mathf.Lerp(1f, 0f, Mathf.Clamp01((k - 0.2f) / 0.8f));
                }
            }
            return;
        }

        // Idle: napas pelan (skala Y 1.00 ke 1.02) & goyang ±1.5 derajat seperti kartu kertas berdiri
        float t = Time.time + idlePhase;
        float breath01 = 0.5f + 0.5f * Mathf.Sin(t * 2.4f);
        float scaleX = 1f;
        float scaleY = Mathf.Lerp(1.00f, 1.02f, breath01);
        float rotZ = Mathf.Sin(t * 1.65f) * 1.5f;
        Vector2 pos = Vector2.zero;

        // Attack: pose serang 0.35s + maju sedikit
        if (attackT >= 0f)
        {
            attackT += dt;
            const float dur = 0.35f;
            float u = attackT / dur;
            if (u >= 1f)
            {
                attackT = -1f;
                SetPose(baseIdlePose, true);
            }
            else
            {
                float arc = Mathf.Sin(u * Mathf.PI);
                pos.x += attackDir * 58f * arc;
                rotZ = -attackDir * 5.5f * arc;
                scaleX *= 1f + 0.04f * arc;
                scaleY *= 1f - 0.03f * arc;
            }
        }

        // Hit: pose kena + gepeng singkat + goyang
        if (hitT >= 0f)
        {
            hitT += dt;
            float dur = hitLight ? 0.24f : 0.38f;
            float u = hitT / dur;
            if (u >= 1f)
            {
                hitT = -1f;
                if (spriteImage != null) spriteImage.color = baseTint;
                if (attackT < 0f && specialT < 0f) SetPose(baseIdlePose, true);
            }
            else
            {
                float damp = 1f - u;
                float squashAmp = hitLight ? 0.07f : 0.14f;
                float squash = Mathf.Sin(Mathf.Clamp01(u / 0.45f) * Mathf.PI);
                scaleX *= 1f + squashAmp * squash;
                scaleY *= 1f - squashAmp * squash;
                float kb = hitKnockbackPx * Mathf.Sin(Mathf.Clamp01(u / 0.75f) * Mathf.PI);
                float shakeAmp = hitLight ? 6f : 12f;
                pos.x += hitDir * kb + Mathf.Sin(u * 38f) * shakeAmp * damp;
                rotZ = -hitDir * (hitLight ? 4f : 8f) * damp;
                if (spriteImage != null)
                {
                    float flash = u < 0.30f ? (1f - u / 0.30f) : 0f;
                    spriteImage.color = Color.Lerp(baseTint, hitFlashCol, flash);
                }
            }
        }

        // Timed Special burst (e.g., Tuyul curi huruf / Genderuwo kunci / Buto kumpul tenaga)
        if (specialT >= 0f)
        {
            specialT += dt;
            const float dur = 0.56f;
            float u = specialT / dur;
            if (u >= 1f)
            {
                specialT = -1f;
                if (attackT < 0f && hitT < 0f) SetPose(baseIdlePose, true);
            }
            else
            {
                float hop = Mathf.Sin(u * Mathf.PI);
                pos.y += 18f * hop;
                scaleY *= 1f + 0.05f * hop;
            }
        }

        // Paper-flip blink saat ganti sprite: skala X 1 -> 0.85 -> 1 dalam 0.08 detik
        if (swapFlipT >= 0f)
        {
            swapFlipT += dt;
            const float flipDur = 0.08f;
            if (swapFlipT >= flipDur)
            {
                swapFlipT = -1f;
            }
            else
            {
                float f = Mathf.Sin((swapFlipT / flipDur) * Mathf.PI);
                scaleX *= Mathf.Lerp(1f, 0.85f, f);
            }
        }

        visualRoot.anchoredPosition = pos;
        visualRoot.localScale = new Vector3(scaleX, scaleY, 1f);
        visualRoot.localRotation = Quaternion.Euler(0f, 0f, rotZ);
    }

    void UpdateScraps(float dt)
    {
        for (int i = 0; i < ScrapCount; i++)
        {
            if (scrapLife[i] < 0f || scrapImgs[i] == null) continue;
            scrapLife[i] += dt;
            float u = scrapLife[i] / scrapMaxLife[i];
            if (u >= 1f)
            {
                scrapLife[i] = -1f;
                scrapImgs[i].gameObject.SetActive(false);
                continue;
            }
            float t = scrapLife[i];
            // Parabolic paper flutter fall
            float px = scrapStart[i].x + scrapVel[i].x * t;
            float py = scrapStart[i].y + scrapVel[i].y * t - 260f * t * t;
            scrapRts[i].anchoredPosition = new Vector2(px, py);
            scrapRts[i].Rotate(0f, 0f, scrapSpin[i] * dt);
            var c = scrapImgs[i].color;
            c.a = 1f - u * u;
            scrapImgs[i].color = c;
        }
    }

    static Sprite MakeSoftOvalSprite(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float cx = w * 0.5f, cy = h * 0.5f;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = (x + 0.5f - cx) / cx;
                float dy = (y + 0.5f - cy) / cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }

    static Sprite MakePaperScrapSprite(int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        Color edge = new Color(0.35f, 0.22f, 0.12f, 1f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                // Slightly irregular small paper rectangle with dark warm edge
                bool inside = x >= 2 && x <= w - 3 && y >= 2 && y <= h - 3;
                bool border = x == 1 || x == w - 2 || y == 1 || y == h - 2;
                tex.SetPixel(x, y, inside ? Color.white : border ? edge : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f);
    }
}
