using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Minimal letter board: builds a Canvas with a grid of letter tiles; tapping tiles spells a word.
public class LetterGrid : MonoBehaviour
{
    public int columns = 4, rows = 4;

    // Rough Indonesian letter frequency (repeats = weight). shortcut: static weights, replace with dictionary-derived table later.
    const string Bag = "AAAAAAAAAANNNNNNNIIIIIIIEEEEEEKKKKUUUUUTTTTRRRRSSSSMMMMLLLGGGPPPDDDOOOBBHHYJCWFVZ";

    Text wordText;
    string word = "";

    void Start()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        wordText = MakeText("Word", canvas.transform, font, 90);
        var wrt = wordText.rectTransform;
        wrt.anchorMin = wrt.anchorMax = new Vector2(0.5f, 0.8f);
        wrt.sizeDelta = new Vector2(1000, 150);

        var grid = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
        grid.transform.SetParent(canvas.transform, false);
        var grt = (RectTransform)grid.transform;
        grt.anchorMin = grt.anchorMax = new Vector2(0.5f, 0.4f);
        grt.sizeDelta = new Vector2(columns * 220, rows * 220);
        var layout = grid.GetComponent<GridLayoutGroup>();
        layout.cellSize = new Vector2(200, 200);
        layout.spacing = new Vector2(20, 20);
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = columns;

        for (int i = 0; i < columns * rows; i++)
        {
            char letter = Bag[Random.Range(0, Bag.Length)];
            var tile = new GameObject("Tile" + i, typeof(RectTransform), typeof(Image), typeof(Button));
            tile.transform.SetParent(grid.transform, false);
            tile.GetComponent<Image>().color = new Color(0.95f, 0.85f, 0.6f);
            MakeText("Letter", tile.transform, font, 110).text = letter.ToString();
            var btn = tile.GetComponent<Button>();
            btn.onClick.AddListener(() => { word += letter; wordText.text = word; btn.interactable = false; });
        }
    }

    static Text MakeText(string name, Transform parent, Font font, int size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.color = Color.black;
        t.alignment = TextAnchor.MiddleCenter;
        return t;
    }
}
