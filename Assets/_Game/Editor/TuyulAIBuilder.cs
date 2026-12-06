using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Menu: Game Word Block > Buat Prefab Tuyul AI. Takes the layered Art/TuyulAI/tuyul.psb (11 parts on one
// 1024x1152 canvas), wraps each part in a pivot transform at its joint and saves Prefabs/TuyulAI.prefab,
// animated by TuyulRig (idle breathe/head/ears/blink, Hit(), Attack()). Hands and tile ride on the body.
public static class TuyulAIBuilder
{
    const string PsbPath = "Assets/_Game/Art/TuyulAI/tuyul.psb";
    const string PrefabPath = "Assets/_Game/Prefabs/TuyulAI.prefab";
    const float Scale = 0.45f; // ~4.5 units tall, close to the old tuyul

    // Top-left of each layer's pixel bounding box in the canvas (y down), from ArtSource/tuyul/parts.
    static readonly Dictionary<string, Vector2Int> BoxTopLeft = new Dictionary<string, Vector2Int>
    {
        { "ear_L", new Vector2Int(46, 216) }, { "ear_R", new Vector2Int(728, 146) },
        { "leg_L", new Vector2Int(302, 798) }, { "leg_R", new Vector2Int(602, 807) },
        { "body", new Vector2Int(300, 501) }, { "head", new Vector2Int(258, 139) },
        { "eye_L", new Vector2Int(328, 336) }, { "eye_R", new Vector2Int(545, 314) },
        { "tile", new Vector2Int(376, 608) }, { "hand_L", new Vector2Int(329, 681) },
        { "hand_R", new Vector2Int(525, 626) },
    };

    // pivot name, parent pivot, layer measured against, joint position in canvas pixels (y down)
    static readonly (string name, string parent, string layer, Vector2 px)[] Pivots =
    {
        ("body", "root", "body", new Vector2(515, 860)),   // hips
        ("leg_L", "root", "leg_L", new Vector2(395, 840)),  // hip joints
        ("leg_R", "root", "leg_R", new Vector2(672, 845)),
        ("head", "body", "head", new Vector2(515, 570)),   // neck
        ("ear_L", "head", "ear_L", new Vector2(285, 340)), // ear bases
        ("ear_R", "head", "ear_R", new Vector2(750, 300)),
        ("eye_L", "head", "eye_L", new Vector2(395, 382)), // eye centres
        ("eye_R", "head", "eye_R", new Vector2(612, 364)),
    };

    // art layer -> pivot it hangs from
    static readonly Dictionary<string, string> ArtParent = new Dictionary<string, string>
    {
        { "body", "body" }, { "tile", "body" }, { "hand_L", "body" }, { "hand_R", "body" },
        { "leg_L", "leg_L" }, { "leg_R", "leg_R" }, { "head", "head" },
        { "ear_L", "ear_L" }, { "ear_R", "ear_R" }, { "eye_L", "eye_L" }, { "eye_R", "eye_R" },
    };

    static readonly Vector2 Feet = new Vector2(515, 1062);

    [MenuItem("Game Word Block/Buat Prefab Tuyul AI")]
    public static void Build()
    {
        var psb = AssetDatabase.LoadAssetAtPath<GameObject>(PsbPath);
        if (psb == null) { Debug.LogError("TuyulAIBuilder: missing " + PsbPath); return; }

        var src = Object.Instantiate(psb);
        var art = new Dictionary<string, SpriteRenderer>();
        foreach (var sr in src.GetComponentsInChildren<SpriteRenderer>(true))
            art[sr.gameObject.name.Trim()] = sr; // Krita pads layer names with a trailing space
        foreach (var k in BoxTopLeft.Keys)
            if (!art.ContainsKey(k)) { Debug.LogError("TuyulAIBuilder: layer missing in psb: " + k); Object.DestroyImmediate(src); return; }

        // canvas pixel (y down) -> psb world position, measured from the layer's own sprite bounds
        Vector3 World(string layer, Vector2 px)
        {
            var sr = art[layer];
            var b = sr.bounds;
            float ppu = sr.sprite.pixelsPerUnit;
            var tl = BoxTopLeft[layer];
            return new Vector3(b.min.x + (px.x - tl.x) / ppu, b.max.y - (px.y - tl.y) / ppu, 0f);
        }

        var root = new GameObject("TuyulAI");
        var pivots = new Dictionary<string, Transform> { { "root", root.transform } };
        var feet = World("body", Feet);
        foreach (var p in Pivots)
        {
            var t = new GameObject(p.name).transform;
            t.SetParent(pivots[p.parent], false);
            t.position = World(p.layer, p.px) - feet;
            pivots[p.name] = t;
        }
        foreach (var kv in ArtParent)
        {
            var sr = art[kv.Key];
            var go = new GameObject(kv.Key + "_art");
            go.transform.SetParent(pivots[kv.Value], false);
            go.transform.position = sr.transform.position - feet;
            var nr = go.AddComponent<SpriteRenderer>();
            nr.sprite = sr.sprite;
            nr.sortingOrder = sr.sortingOrder;
        }
        Object.DestroyImmediate(src);

        root.transform.localScale = Vector3.one * Scale;
        root.AddComponent<TuyulRig>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        Debug.Log("TuyulAIBuilder: saved " + PrefabPath + (prefab ? "" : " (FAILED)"));
    }
}
