using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Battle screen built from code (no scene setup): uGUI with simple juice (pops, shakes, floating numbers, smooth bars).
// shortcut: placeholder shapes and the built-in font; swap in real art/TextMeshPro for Chapter 1.
public class BattleGame : MonoBehaviour
{
    // Warm "sogan" batik palette: dark browns, cream tiles, gold trim.
    static readonly Color Bg = new Color(0.12f, 0.06f, 0.05f);
    static readonly Color TileColor = new Color(0.98f, 0.91f, 0.76f);
    static readonly Color PickedColor = new Color(1f, 0.80f, 0.30f);
    static readonly Color BgTop = new Color(0.32f, 0.16f, 0.11f);
    static readonly Color Panel1 = new Color(0.20f, 0.10f, 0.07f);
    static readonly Color Maroon = new Color(0.45f, 0.14f, 0.11f);
    static readonly Color DarkGold = new Color(0.55f, 0.33f, 0.12f);
    static readonly Color FireColor = new Color(1f, 0.55f, 0.25f);
    static readonly Color HealColor = new Color(0.55f, 0.90f, 0.55f);
    static readonly Color LockedColor = new Color(0.35f, 0.35f, 0.38f);
    static readonly Color Ink = new Color(0.18f, 0.12f, 0.08f);
    static readonly Color Gold = new Color(0.96f, 0.76f, 0.32f);
    static readonly Color[] EnemyColors = { new Color(0.80f, 0.87f, 0.72f), new Color(0.50f, 0.38f, 0.32f), new Color(0.85f, 0.32f, 0.25f) };

    HashSet<string> dictionary;
    Battle battle;
    readonly List<int> picks = new List<int>();

    Font font;
    Sprite circle, square, rounded;
    RectTransform root, enemyBody;
    Image enemyImage, enemyAura, enemyBar, playerBar, flash, intentPill;
    Text enemyName, enemyHpText, enemyCountText, intentText, playerHpText, wordText, logText, endText;
    CanvasGroup attackGroup;
    readonly Shadow[] tileShadows = new Shadow[Battle.Size];
    readonly Button[] tiles = new Button[Battle.Size];
    readonly Text[] tileLetters = new Text[Battle.Size], tileValues = new Text[Battle.Size];
    GameObject actions, endPanel;
    float enemyFill = 1, playerFill = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<BattleGame>() == null) new GameObject("BattleGame").AddComponent<BattleGame>();
    }

    void Start()
    {
        var text = Resources.Load<TextAsset>("kata");
        dictionary = new HashSet<string>();
        foreach (var line in text.text.Split('\n')) { var w = line.Trim(); if (w.Length > 0) dictionary.Add(w); }
        SelfCheck();
        BuildUi();
        NewBattle();
    }

    // Quick rule checks; failures show up as errors in the Console.
    void SelfCheck()
    {
        Debug.Assert(dictionary.Contains("makan") && dictionary.Contains("dimakan") && !dictionary.Contains("xyz"), "Kamus tidak termuat dengan benar");
        Debug.Assert(!dictionary.Contains("bangsat"), "Kata kasar masih ada di kamus");
        Debug.Assert(Battle.LengthBonus(3) == 1f && Battle.LengthBonus(5) == 2f && Battle.LengthBonus(7) == 3.5f, "Bonus panjang kata salah");
        Debug.Assert(Battle.LetterValue('a') == 1 && Battle.LetterValue('q') == 5, "Nilai huruf salah");

        var b = new Battle(dictionary, 1);
        int hp = b.Enemies[0].Hp;
        for (int i = 0; i < 4; i++) b.Shuffle(); // Tuyul: attack, attack, steal, attack
        Debug.Assert(b.PlayerHp == Battle.PlayerMaxHp - 3 * b.Enemies[0].Attack && b.Enemies[0].Hp == hp, "Giliran musuh salah: HP " + b.PlayerHp);
        Debug.Log($"Prototipe siap: {dictionary.Count} kata dimuat, cek aturan selesai.");
    }

    void NewBattle()
    {
        battle = new Battle(dictionary, System.Environment.TickCount);
        picks.Clear();
        enemyFill = playerFill = 1;
        Refresh();
        for (int i = 0; i < Battle.Size; i++) StartCoroutine(Appear(tiles[i].transform, i * 0.02f));
    }

    // ---------- turns ----------

    void OnTile(int i)
    {
        if (picks.Contains(i) || !battle.CanPick(i)) return;
        picks.Add(i);
        StartCoroutine(Pop(tiles[i].transform));
        Refresh();
    }

    void OnAttack()
    {
        var enemy = battle.Current;
        int enemyHp = enemy.Hp, playerHp = battle.PlayerHp, index = battle.EnemyIndex;
        var used = new List<int>(picks);
        if (!battle.Submit(picks))
        {
            StartCoroutine(Shake(wordText.rectTransform, 12));
            logText.text = battle.Log;
            return;
        }
        picks.Clear();
        int dealt = enemyHp - Mathf.Max(0, enemy.Hp);
        StartCoroutine(Shake(enemyBody, 10 + dealt));
        StartCoroutine(FloatText("-" + dealt, Gold, enemyBody, 70 + Mathf.Min(dealt, 60)));
        if (battle.PlayerHp > playerHp) StartCoroutine(FloatText("+" + (battle.PlayerHp - playerHp), HealColor, playerBar.rectTransform, 50));
        foreach (var i in used) StartCoroutine(Appear(tiles[i].transform, 0.1f));
        if (battle.EnemyIndex != index) StartCoroutine(Appear(enemyBody, 0.3f));
        AfterEnemy(playerHp);
    }

    void OnShuffle()
    {
        int playerHp = battle.PlayerHp;
        picks.Clear();
        battle.Shuffle();
        for (int i = 0; i < Battle.Size; i++) StartCoroutine(Appear(tiles[i].transform, i * 0.02f));
        AfterEnemy(playerHp);
    }

    void OnUndo()
    {
        if (picks.Count > 0) picks.RemoveAt(picks.Count - 1);
        Refresh();
    }

    void AfterEnemy(int playerHpBefore)
    {
        int hurt = Mathf.Min(playerHpBefore, playerHpBefore - battle.PlayerHp);
        if (hurt > 0)
        {
            StartCoroutine(Shake(root, 6 + hurt));
            StartCoroutine(Flash());
            StartCoroutine(FloatText("-" + hurt, new Color(1f, 0.4f, 0.4f), playerBar.rectTransform, 50));
        }
        Refresh();
    }

    // ---------- view ----------

    void Refresh()
    {
        var e = battle.Current;
        enemyBody.gameObject.SetActive(e != null);
        enemyAura.gameObject.SetActive(e != null);
        if (e != null)
        {
            enemyImage.color = EnemyColors[battle.EnemyIndex % EnemyColors.Length];
            enemyAura.color = new Color(enemyImage.color.r, enemyImage.color.g, enemyImage.color.b, 0.12f);
            enemyName.text = e.Name;
            enemyHpText.text = $"{Mathf.Max(0, e.Hp)} / {e.MaxHp}";
            enemyCountText.text = $"MUSUH {battle.EnemyIndex + 1} / {battle.Enemies.Count}";
            bool special = e.Next != EnemyAction.Attack;
            intentText.text = "Berikutnya: " + Intent(e);
            intentText.color = special ? Ink : Color.white;
            intentPill.color = special ? Gold : Maroon;
        }
        playerHpText.text = $"KAMU   {battle.PlayerHp} / {Battle.PlayerMaxHp}";

        for (int i = 0; i < Battle.Size; i++)
        {
            var t = battle.Board[i];
            bool picked = picks.Contains(i);
            tiles[i].targetGraphic.color = t.Locked ? LockedColor : picked ? PickedColor : t.Kind == TileKind.Fire ? FireColor : t.Kind == TileKind.Heal ? HealColor : TileColor;
            tiles[i].interactable = !battle.Won && !battle.Lost;
            tileLetters[i].text = t.Empty ? "" : t.Locked ? "×" : char.ToUpper(t.Letter).ToString();
            tileValues[i].text = t.Empty || t.Locked ? "" : Battle.LetterValue(t.Letter).ToString();
            tiles[i].GetComponent<CanvasGroup>().alpha = t.Empty ? 0.25f : 1f;
            tileShadows[i].enabled = !picked && !t.Empty; // picked tiles look pressed in
        }

        string word = battle.WordOf(picks).ToUpper();
        bool valid = picks.Count >= Battle.MinWordLength && dictionary.Contains(battle.WordOf(picks));
        wordText.text = word.Length == 0 ? "Ketuk huruf untuk menyusun kata" : valid ? $"{word}  <color=#FFD659>{battle.Damage(picks)}</color>" : word;
        wordText.fontSize = word.Length == 0 ? 36 : 64;
        wordText.color = word.Length == 0 ? new Color(1, 1, 1, 0.45f) : valid ? Color.white : new Color(1, 1, 1, 0.7f);
        attackGroup.alpha = valid ? 1f : 0.45f; // still clickable so a wrong word gets its message
        logText.text = battle.Log;

        bool over = battle.Won || battle.Lost;
        actions.SetActive(!over);
        endPanel.SetActive(over);
        endText.text = battle.Won ? "MENANG!\nSemua musuh kalah." : "KALAH...";
    }

    void Update()
    {
        if (battle == null) return;
        var e = battle.Current;
        enemyFill = Mathf.MoveTowards(enemyFill, e == null ? 0 : Mathf.Max(0, e.Hp) / (float)e.MaxHp, Time.deltaTime * 1.5f);
        playerFill = Mathf.MoveTowards(playerFill, battle.PlayerHp / (float)Battle.PlayerMaxHp, Time.deltaTime * 1.5f);
        SetFill(enemyBar, enemyFill);
        SetFill(playerBar, playerFill);
    }

    static void SetFill(Image bar, float f) => bar.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(f), 1);

    static string Intent(Enemy e) => e.Next switch
    {
        EnemyAction.Attack => $"serang ({e.Attack})",
        EnemyAction.Steal => "curi 1 huruf",
        EnemyAction.Lock => "kunci 2 ubin",
        EnemyAction.Charge => "kumpulkan tenaga",
        EnemyAction.Smash => $"HANTAM KERAS ({e.Attack * 3})",
        _ => ""
    };

    // ---------- juice ----------

    IEnumerator Pop(Transform t)
    {
        for (float k = 0; k < 1; k += Time.deltaTime / 0.15f) { t.localScale = Vector3.one * (1 + 0.15f * Mathf.Sin(k * Mathf.PI)); yield return null; }
        t.localScale = Vector3.one;
    }

    IEnumerator Appear(Transform t, float delay)
    {
        t.localScale = Vector3.zero;
        yield return new WaitForSeconds(delay);
        for (float k = 0; k < 1; k += Time.deltaTime / 0.2f) { t.localScale = Vector3.one * (1 + 0.2f * Mathf.Sin(k * Mathf.PI)) * k; yield return null; }
        t.localScale = Vector3.one;
    }

    IEnumerator Shake(RectTransform t, float strength)
    {
        var home = t.anchoredPosition;
        for (float k = 0; k < 1; k += Time.deltaTime / 0.3f) { t.anchoredPosition = home + Random.insideUnitCircle * strength * (1 - k); yield return null; }
        t.anchoredPosition = home;
    }

    IEnumerator Flash()
    {
        for (float k = 0; k < 1; k += Time.deltaTime / 0.35f) { flash.color = new Color(1, 0, 0, 0.35f * (1 - k)); yield return null; }
        flash.color = Color.clear;
    }

    IEnumerator FloatText(string s, Color c, RectTransform anchor, int size)
    {
        var t = MakeText(root, s, size, c, FontStyle.Bold);
        t.raycastTarget = false;
        var rt = t.rectTransform;
        rt.sizeDelta = new Vector2(400, 150);
        rt.position = anchor.position;
        var start = rt.anchoredPosition;
        for (float k = 0; k < 1; k += Time.deltaTime / 0.9f)
        {
            rt.anchoredPosition = start + new Vector2(0, 160 * k);
            t.color = new Color(c.r, c.g, c.b, 1 - k * k);
            yield return null;
        }
        Destroy(t.gameObject);
    }

    // ---------- building ----------

    void BuildUi()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        circle = MakeCircle(128);
        square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        rounded = MakeRounded(96, 32);

        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        var canvas = new GameObject("BattleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var bg = MakeImage(canvas.transform, Gradient(BgTop, Bg), Color.white);
        Stretch(bg.rectTransform);
        var batik = MakeImage(canvas.transform, Kawung(64), new Color(Gold.r, Gold.g, Gold.b, 0.07f));
        batik.type = Image.Type.Tiled;
        batik.pixelsPerUnitMultiplier = 0.6f; // ~107px per motif at 1080 wide
        batik.raycastTarget = false;
        Stretch(batik.rectTransform);
        root = new GameObject("Root", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(canvas.transform, false);
        root.sizeDelta = new Vector2(1080, 1920);

        // Layout: one content width (board width) shared by bars, board and buttons.
        const float size = 200, gap = 16, width = 4 * size + 3 * gap;

        // Enemy arena
        Framed(root, Panel1, Gold, 40, 0, 648, width + 40, 620);
        enemyCountText = MakeText(root, "", 30, Gold, FontStyle.Bold);
        Place(enemyCountText.rectTransform, 0, 905, 600, 44);
        foreach (var x in new[] { -150f, 150f }) Diamond(root, x, 905, 18);
        enemyAura = MakeImage(root, circle, Color.clear);
        Place(enemyAura.rectTransform, 0, 700, 360, 360);
        Place(MakeImage(root, circle, new Color(0, 0, 0, 0.35f)).rectTransform, 0, 562, 240, 46); // ground shadow
        enemyBody = MakeImage(root, circle, Color.white).rectTransform;
        enemyImage = enemyBody.GetComponent<Image>();
        Place(enemyBody, 0, 700, 280, 280);
        BuildFace(enemyBody);
        var banner = Framed(root, Maroon, Gold, 30, 0, 512, 380, 62, 4);
        enemyName = MakeText(banner.transform, "", 40, Color.white, FontStyle.Bold);
        Stretch(enemyName.rectTransform);
        foreach (var x in new[] { -215f, 215f }) Diamond(root, x, 512, 22);
        enemyBar = MakeBar(448, 640, new Color(0.90f, 0.30f, 0.30f), out enemyHpText);
        intentPill = Framed(root, Maroon, Gold, 32, 0, 386, 640, 64, 4);
        intentText = MakeText(intentPill.transform, "", 32, Color.white, FontStyle.Bold);
        Stretch(intentText.rectTransform);

        // Word being built + feedback
        wordText = MakeText(root, "", 64, Color.white, FontStyle.Bold);
        wordText.supportRichText = true;
        Place(wordText.rectTransform, 0, 275, 1040, 90);
        logText = MakeText(root, "", 30, new Color(1, 1, 1, 0.8f), FontStyle.Normal);
        Place(logText.rectTransform, 0, 210, 1000, 50);

        // Board tray + tiles
        const float top = 60;
        Framed(root, Panel1, Gold, 32, 0, top - 1.5f * (size + gap), width + 40, width + 40);
        for (int i = 0; i < Battle.Size; i++)
        {
            int idx = i;
            var img = Panel(root, TileColor, 22);
            img.gameObject.AddComponent<CanvasGroup>();
            var edge = img.gameObject.AddComponent<Outline>();
            edge.effectColor = DarkGold;
            edge.effectDistance = new Vector2(3, 3);
            tileShadows[i] = AddShadow(img, 9);
            float x = (i % 4 - 1.5f) * (size + gap), y = top - (i / 4) * (size + gap);
            Place(img.rectTransform, x, y, size, size);
            var b = img.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.targetGraphic = img;
            b.onClick.AddListener(() => OnTile(idx));
            tiles[i] = b;
            tileLetters[i] = MakeText(img.rectTransform, "", 104, Ink, FontStyle.Bold);
            Stretch(tileLetters[i].rectTransform);
            tileValues[i] = MakeText(img.rectTransform, "", 30, new Color(Ink.r, Ink.g, Ink.b, 0.6f), FontStyle.Bold);
            tileValues[i].alignment = TextAnchor.LowerRight;
            Stretch(tileValues[i].rectTransform, 16);
        }

        // Player HP, right above the actions it pays for
        playerBar = MakeBar(-745, width, new Color(0.35f, 0.82f, 0.45f), out playerHpText);

        // Actions: primary is wide and gold, secondary ones are quiet
        actions = new GameObject("Actions", typeof(RectTransform));
        actions.transform.SetParent(root, false);
        float left = -width / 2, side = 200, main = width - 2 * (side + gap);
        attackGroup = MakeButton(actions.transform, "SERANG", left + main / 2, -855, main, Gold, OnAttack).gameObject.AddComponent<CanvasGroup>();
        MakeButton(actions.transform, "Hapus", left + main + gap + side / 2, -855, side, Maroon, OnUndo);
        MakeButton(actions.transform, "Acak", width / 2 - side / 2, -855, side, Maroon, OnShuffle);

        // End overlay
        endPanel = MakeImage(root, square, new Color(0, 0, 0, 0.7f)).gameObject;
        Stretch(endPanel.GetComponent<RectTransform>());
        endText = MakeText(endPanel.transform, "", 90, Gold, FontStyle.Bold);
        Place(endText.rectTransform, 0, 150, 1000, 300);
        MakeButton(endPanel.transform, "Main lagi", 0, -150, 500, Gold, NewBattle);

        flash = MakeImage(canvas.transform, square, Color.clear);
        flash.raycastTarget = false;
        Stretch(flash.rectTransform);
    }

    Image MakeBar(float y, float w, Color c, out Text label)
    {
        var back = Framed(root, new Color(0.08f, 0.04f, 0.03f), Gold, 22, 0, y, w, 44, 4);
        var fill = Panel(back.rectTransform, c, 22);
        Stretch(fill.rectTransform);
        label = MakeText(back.rectTransform, "", 28, Color.white, FontStyle.Bold);
        Stretch(label.rectTransform);
        label.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.5f);
        return fill;
    }

    Button MakeButton(Transform parent, string label, float x, float y, float w, Color c, UnityEngine.Events.UnityAction onClick)
    {
        bool primary = c == Gold;
        var img = Framed(parent, c, primary ? DarkGold : Gold, 26, x, y, w, 120);
        var frame = img.transform.parent.GetComponent<Image>();
        AddShadow(frame, 8);
        var b = frame.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(() => { StartCoroutine(Pop(frame.transform)); onClick(); });
        var t = MakeText(img.rectTransform, label, 44, primary ? Ink : Color.white, FontStyle.Bold);
        Stretch(t.rectTransform);
        return b;
    }

    // Rounded box: the corner radius stays the same whatever the box size (9-sliced sprite).
    Image Panel(Transform parent, Color c, float radius)
    {
        var img = MakeImage(parent, rounded, c);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 32f / radius;
        return img;
    }

    // Gold-edged box; returns the inner fill (its parent is the frame).
    Image Framed(Transform parent, Color fill, Color edge, float radius, float x, float y, float w, float h, float thick = 6)
    {
        var frame = Panel(parent, edge, radius);
        Place(frame.rectTransform, x, y, w, h);
        var inner = Panel(frame.rectTransform, fill, radius - thick);
        Stretch(inner.rectTransform, thick);
        return inner;
    }

    void Diamond(Transform parent, float x, float y, float s)
    {
        var d = MakeImage(parent, square, Gold).rectTransform;
        Place(d, x, y, s, s);
        d.localRotation = Quaternion.Euler(0, 0, 45);
    }

    // shortcut: placeholder face made of circles until the real enemy art exists.
    void BuildFace(RectTransform body)
    {
        foreach (var x in new[] { -55f, 55f })
        {
            Place(MakeImage(body, circle, Color.white).rectTransform, x, 28, 70, 80);
            Place(MakeImage(body, circle, Ink).rectTransform, x + 6, 20, 38, 46);
            Place(MakeImage(body, circle, Color.white).rectTransform, x + 14, 32, 12, 12); // eye shine
            Place(MakeImage(body, circle, new Color(1f, 0.45f, 0.45f, 0.45f)).rectTransform, x * 1.55f, -30, 56, 30); // cheek
        }
        Place(MakeImage(body, circle, Ink).rectTransform, 0, -55, 44, 20); // mouth
    }

    static Shadow AddShadow(Graphic g, float depth)
    {
        var s = g.gameObject.AddComponent<Shadow>();
        s.effectColor = new Color(0, 0, 0, 0.35f);
        s.effectDistance = new Vector2(0, -depth);
        return s;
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

    Text MakeText(Transform parent, string s, int size, Color c, FontStyle style)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.color = c; t.fontStyle = style; t.text = s;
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

    static void Stretch(RectTransform rt, float pad = 0)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.one * pad; rt.offsetMax = -Vector2.one * pad;
    }

    // n x n white square with anti-aliased corners of radius r, 9-sliced at r.
    static Sprite MakeRounded(int n, int r)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(Mathf.Clamp(x + 0.5f, r, n - r), Mathf.Clamp(y + 0.5f, r, n - r));
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), p) + 0.5f)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    // Kawung batik motif: four ovals around a point, line-art, tileable.
    static Sprite Kawung(int n)
    {
        var tex = new Texture2D(n, n) { wrapMode = TextureWrapMode.Repeat };
        float c = n / 2f, off = n * 0.2f, a = n * 0.24f, b = n * 0.13f, k = 0.70710678f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float px = x + 0.5f, py = y + 0.5f, alpha = 0;
                foreach (var sx in new[] { -1, 1 })
                    foreach (var sy in new[] { -1, 1 })
                    {
                        // oval centred on a diagonal, long axis pointing at the middle
                        float dx = px - (c + sx * off), dy = py - (c + sy * off);
                        float u = (dx * sx + dy * sy) * k, v = (dx * sy - dy * sx) * k;
                        float e = Mathf.Sqrt(u * u / (a * a) + v * v / (b * b));
                        alpha = Mathf.Max(alpha, Mathf.Clamp01(1 - Mathf.Abs(e - 1) * 8));
                    }
                float dc = Vector2.Distance(new Vector2(px, py), new Vector2(c, c));
                float corner = Vector2.Distance(new Vector2(Mathf.Min(px, n - px), Mathf.Min(py, n - py)), Vector2.zero);
                alpha = Mathf.Max(alpha, Mathf.Clamp01(n * 0.06f - dc), Mathf.Clamp01(n * 0.06f - corner));
                tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }

    static Sprite Gradient(Color top, Color bottom)
    {
        var tex = new Texture2D(1, 2) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        tex.SetPixel(0, 0, bottom); tex.SetPixel(0, 1, top);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 2), Vector2.one * 0.5f);
    }

    static Sprite MakeCircle(int n)
    {
        var tex = new Texture2D(n, n);
        float r = n / 2f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)))));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * 0.5f);
    }
}
