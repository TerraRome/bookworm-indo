using System.IO;
using UnityEditor;
using UnityEngine;

// Menu: Game Word Block > Buat Prefab Tuyul. Imports the part PNGs with the right pivots,
// stacks them into a cut-out rig and saves Assets/_Game/Prefabs/Tuyul.prefab.
public static class TuyulBuilder
{
    const string ArtDir = "Assets/_Game/Art/Tuyul";
    const string PrefabPath = "Assets/_Game/Prefabs/Tuyul.prefab";
    const float UnitsPerSvg = 4f / 100f; // parts rendered at 4 px per svg unit, 100 px per Unity unit
    static readonly Vector2 Feet = new Vector2(50f, 107f); // root origin in the svg frame

    // name, parent, sprite pivot (0..1, bottom-left), pivot position in the 100x110 svg frame. Back to front.
    static readonly (string name, string parent, float px, float py, float wx, float wy)[] Parts =
    {
        ("ear_L", "head", 0.9231f, 0.5455f, 30f, 38f),
        ("ear_R", "head", 0.1026f, 0.5455f, 70f, 38f),
        ("leg_L", "root", 0.5000f, 0.9286f, 42f, 96f),
        ("leg_R", "root", 0.5000f, 0.9286f, 58f, 96f),
        ("body", "root", 0.5000f, 0.0556f, 50f, 100f),
        ("arm_L", "body", 0.7083f, 0.2692f, 33f, 84f),
        ("arm_R", "body", 0.2917f, 0.2692f, 67f, 84f),
        ("head", "body", 0.5000f, 0.0625f, 50f, 70f),
        ("eye_L", "head", 0.5238f, 0.5000f, 38f, 45f),
        ("eye_R", "head", 0.5238f, 0.5000f, 61f, 45f),
    };

    [MenuItem("Game Word Block/Buat Prefab Tuyul")]
    public static void Build()
    {
        var root = new GameObject("Tuyul");
        var byName = new System.Collections.Generic.Dictionary<string, (Transform t, Vector2 w)>();
        byName["root"] = (root.transform, Feet);

        // create every part first: ears and eyes are drawn before/after the head but parented to it
        foreach (var p in Parts) byName[p.name] = (new GameObject(p.name).transform, new Vector2(p.wx, p.wy));

        for (int i = 0; i < Parts.Length; i++)
        {
            var p = Parts[i];
            string path = $"{ArtDir}/{p.name}.png";
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            if (imp == null) { Debug.LogError("Tidak ada: " + path); Object.DestroyImmediate(root); return; }
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMode = (int)SpriteImportMode.Single;
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = new Vector2(p.px, p.py);
            s.spritePixelsPerUnit = 100;
            s.alphaIsTransparency = true;
            imp.textureType = TextureImporterType.Sprite;
            imp.SetTextureSettings(s);
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();

            var (t, w) = byName[p.name];
            var (pt, pw) = byName[p.parent];
            t.SetParent(pt, false);
            t.localPosition = new Vector3(w.x - pw.x, -(w.y - pw.y), 0f) * UnitsPerSvg;
            var sr = t.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            sr.sortingOrder = i;
        }

        root.AddComponent<TuyulRig>();
        Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        Selection.activeObject = prefab;
        Debug.Log("Prefab Tuyul dibuat: " + PrefabPath);
    }
}
