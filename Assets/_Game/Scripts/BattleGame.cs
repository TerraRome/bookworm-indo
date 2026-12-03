using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Battle screen built from code (no scene setup): uGUI with simple juice (pops, shakes, floating numbers, smooth bars).
// shortcut: placeholder shapes and the built-in font; swap in real art/TextMeshPro for Chapter 1.
public class BattleGame : MonoBehaviour
{
    static readonly Color Bg = new Color(0.07f, 0.16f, 0.18f);
    static readonly Color TileColor = new Color(0.96f, 0.88f, 0.70f);
    static readonly Color PickedColor = new Color(0.62f, 0.55f, 0.42f);
    static readonly Color FireColor = new Color(1f, 0.55f, 0.25f);
    static readonly Color HealColor = new Color(0.55f, 0.90f, 0.55f);
    static readonly Color LockedColor = new Color(0.35f, 0.35f, 0.38f);
    static readonly Color Ink = new Color(0.18f, 0.12f, 0.08f);
    static readonly Color Gold = new Color(1f, 0.84f, 0.35f);
    static readonly Color[] EnemyColors = { new Color(0.55f, 0.75f, 0.95f), new Color(0.45f, 0.35f, 0.30f), new Color(0.85f, 0.30f, 0.25f) };

    HashSet<string> dictionary;
    Battle battle;
    readonly List<int> picks = new List<int>();

    Font font;
    Sprite circle, square;
    RectTransform root, enemyBody;
    Image enemyImage, enemyBar, playerBar, flash;
    Text enemyName, enemyHpText, intentText, playerHpText, wordText, logText, endText;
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
        if (e != null)
        {
            enemyImage.color = EnemyColors[battle.EnemyIndex % EnemyColors.Length];
            enemyName.text = e.Name;
            enemyHpText.text = $"{Mathf.Max(0, e.Hp)}/{e.MaxHp}   ·   musuh {battle.EnemyIndex + 1}/{battle.Enemies.Count}";
            intentText.text = "Giliran depan: " + Intent(e);
            intentText.color = e.Next == EnemyAction.Attack ? Color.white : Gold;
        }
        playerHpText.text = $"Kamu  {battle.PlayerHp}/{Battle.PlayerMaxHp}";

        for (int i = 0; i < Battle.Size; i++)
        {
            var t = battle.Board[i];
            bool picked = picks.Contains(i);
            tiles[i].targetGraphic.color = t.Locked ? LockedColor : picked ? PickedColor : t.Kind == TileKind.Fire ? FireColor : t.Kind == TileKind.Heal ? HealColor : TileColor;
            tiles[i].interactable = !battle.Won && !battle.Lost;
            tileLetters[i].text = t.Empty ? "" : t.Locked ? "×" : char.ToUpper(t.Letter).ToString();
            tileValues[i].text = t.Empty || t.Locked ? "" : Battle.LetterValue(t.Letter).ToString();
            tiles[i].GetComponent<CanvasGroup>().alpha = t.Empty ? 0.25f : 1f;
        }

        string word = battle.WordOf(picks).ToUpper();
        bool valid = picks.Count >= Battle.MinWordLength && dictionary.Contains(battle.WordOf(picks));
        wordText.text = word.Length == 0 ? "Ketuk huruf untuk menyusun kata" : valid ? $"{word}  <color=#FFD659>{battle.Damage(picks)}</color>" : word;
        wordText.fontSize = word.Length == 0 ? 40 : 64;
        wordText.color = word.Length == 0 ? new Color(1, 1, 1, 0.5f) : valid ? Color.white : new Color(1, 1, 1, 0.75f);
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

        var bg = MakeImage(canvas.transform, square, Bg);
        Stretch(bg.rectTransform);
        root = new GameObject("Root", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(canvas.transform, false);
        root.sizeDelta = new Vector2(1080, 1920);

        // Enemy
        enemyBody = MakeImage(root, circle, Color.white).rectTransform;
        enemyImage = enemyBody.GetComponent<Image>();
        Place(enemyBody, 0, 720, 300, 300);
        enemyName = MakeText(enemyBody, "", 52, Ink, FontStyle.Bold);
        Stretch(enemyName.rectTransform);
        enemyHpText = MakeText(root, "", 34, Color.white, FontStyle.Normal);
        Place(enemyHpText.rectTransform, 0, 520, 900, 50);
        enemyBar = MakeBar(new Vector2(0, 475), new Color(0.85f, 0.25f, 0.25f));
        intentText = MakeText(root, "", 38, Color.white, FontStyle.Bold);
        Place(intentText.rectTransform, 0, 420, 1000, 60);

        // Player
        playerHpText = MakeText(root, "", 34, Color.white, FontStyle.Normal);
        Place(playerHpText.rectTransform, 0, 350, 900, 50);
        playerBar = MakeBar(new Vector2(0, 305), new Color(0.30f, 0.80f, 0.40f));

        // Word
        wordText = MakeText(root, "", 64, Color.white, FontStyle.Bold);
        wordText.supportRichText = true;
        Place(wordText.rectTransform, 0, 205, 1040, 110);

        // Board
        const float size = 210, gap = 18;
        for (int i = 0; i < Battle.Size; i++)
        {
            int idx = i;
            var img = MakeImage(root, square, TileColor);
            img.gameObject.AddComponent<CanvasGroup>();
            float x = (i % 4 - 1.5f) * (size + gap), y = 60 - (i / 4) * (size + gap);
            Place(img.rectTransform, x, y, size, size);
            var b = img.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.targetGraphic = img;
            b.onClick.AddListener(() => OnTile(idx));
            tiles[i] = b;
            tileLetters[i] = MakeText(img.rectTransform, "", 110, Ink, FontStyle.Bold);
            Stretch(tileLetters[i].rectTransform);
            tileValues[i] = MakeText(img.rectTransform, "", 34, Ink, FontStyle.Normal);
            tileValues[i].alignment = TextAnchor.LowerRight;
            Stretch(tileValues[i].rectTransform, 14);
        }

        // Actions
        actions = new GameObject("Actions", typeof(RectTransform));
        actions.transform.SetParent(root, false);
        MakeButton(actions.transform, "SERANG", -232, -805, 430, Gold, OnAttack);
        MakeButton(actions.transform, "Hapus", 116, -805, 230, TileColor, OnUndo);
        MakeButton(actions.transform, "Acak", 348, -805, 198, TileColor, OnShuffle);

        logText = MakeText(root, "", 32, new Color(1, 1, 1, 0.85f), FontStyle.Normal);
        Place(logText.rectTransform, 0, -910, 1000, 90);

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

    Image MakeBar(Vector2 pos, Color c)
    {
        var back = MakeImage(root, square, new Color(0, 0, 0, 0.4f));
        Place(back.rectTransform, pos.x, pos.y, 800, 34);
        var fill = MakeImage(back.rectTransform, square, c);
        Stretch(fill.rectTransform);
        return fill;
    }

    void MakeButton(Transform parent, string label, float x, float y, float w, Color c, UnityEngine.Events.UnityAction onClick)
    {
        var img = MakeImage(parent, square, c);
        Place(img.rectTransform, x, y, w, 120);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(() => { StartCoroutine(Pop(img.transform)); onClick(); });
        var t = MakeText(img.rectTransform, label, 52, Ink, FontStyle.Bold);
        Stretch(t.rectTransform);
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
