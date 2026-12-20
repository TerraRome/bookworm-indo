using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

// Editor utility untuk TASK-004:
// 1) Import 20 cutout karakter (Max Size 512, ASTC_6x6 Android, pivot bottom-center) + 1 Sprite Atlas per karakter
// 2) Import 5 layer background arena (Max Size 1024, ASTC_6x6 Android)
// 3) Buat 4 Prefab PaperPuppet di Assets/_Game/Prefabs/Paper/ (Tuyul, Genderuwo, Buto, Hero)
// 4) Hubungkan semua prefab & 5 layer arena ke komponen BattleGame di Scenes/Main.unity
public static class PaperAssetBuilder
{
    const string PaperArtRoot = "Assets/_Game/Art/Paper";
    const string PaperPrefabRoot = "Assets/_Game/Prefabs/Paper";
    const string MainScenePath = "Assets/_Game/Scenes/Main.unity";

    // Target scale in battle arena (1080x720): 58 px per world unit -> Tuyul ~245 px, Hero ~274 px, Genderuwo ~345 px, Buto ~418 px.
    const float ArenaPxPerWorldUnit = 58f;

    struct CharDef
    {
        public string Name;
        public float WorldFrame; // World units across original 1024x1024 canvas
        public float FacingSign; // +1 Hero (right), -1 Enemies (left)
        public float ShadowWidthFrac;
    }

    static readonly CharDef[] Characters =
    {
        new CharDef { Name = "Tuyul",     WorldFrame = 5.25f,  FacingSign = -1f, ShadowWidthFrac = 0.54f },
        new CharDef { Name = "Genderuwo", WorldFrame = 8.10f,  FacingSign = -1f, ShadowWidthFrac = 0.62f },
        new CharDef { Name = "Buto",      WorldFrame = 10.20f, FacingSign = -1f, ShadowWidthFrac = 0.60f },
        new CharDef { Name = "Hero",      WorldFrame = 6.50f,  FacingSign =  1f, ShadowWidthFrac = 0.52f },
    };

    static readonly string[] PoseFiles = { "standby.png", "serang.png", "kena.png", "jurus.png", "kalah.png" };
    static readonly string[] ArenaFiles =
    {
        "bg_1_langit.png", "bg_2_gunung.png", "bg_3_bukit.png", "bg_4_tanah.png", "bg_5_depan.png"
    };
    static readonly string[] MapTileFiles =
    {
        "peta_jawa_dasar_1.png", "peta_jawa_dasar_2.png", "peta_jawa_dasar_3.png"
    };

    [MenuItem("Game Word Block/Bangun Aset & Prefab Kertas")]
    public static void BuildAll()
    {
        AssetDatabase.Refresh();
        Directory.CreateDirectory(PaperPrefabRoot);

        // 1. Configure 5 arena background layers (Max Size 1024, Android ASTC 6x6)
        var arenaSprites = new Sprite[ArenaFiles.Length];
        for (int i = 0; i < ArenaFiles.Length; i++)
        {
            string path = $"{PaperArtRoot}/Arena/{ArenaFiles[i]}";
            ConfigureTexture(path, 1024, new Vector2(0.5f, 0f), TextureImporterFormat.ASTC_6x6);
            arenaSprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // 2. Configure 4 characters (Max Size 512, pivot bottom-center, 1 SpriteAtlas each, 1 Prefab each)
        var prefabs = new GameObject[Characters.Length];
        for (int c = 0; c < Characters.Length; c++)
        {
            var def = Characters[c];
            string dir = $"{PaperArtRoot}/{def.Name}";
            var sprites = new Sprite[PoseFiles.Length];
            int origW = 512, origH = 512;

            for (int p = 0; p < PoseFiles.Length; p++)
            {
                string path = $"{dir}/{PoseFiles[p]}";
                ConfigureTexture(path, 512, new Vector2(0.5f, 0.015f), TextureImporterFormat.ASTC_6x6);
                if (p == 0) ReadPngDimensions(path, out origW, out origH);
                sprites[p] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }

            CreateCharacterAtlas(def.Name, dir, sprites);
            prefabs[c] = CreateCharacterPrefab(def, sprites, origW, origH);
        }

        // 2b. Configure 3 Java map tiles (Max Size 2048, Android ASTC 6x6, no mipmap)
        var mapSprites = new Sprite[MapTileFiles.Length];
        for (int i = 0; i < MapTileFiles.Length; i++)
        {
            string path = $"{PaperArtRoot}/Peta/{MapTileFiles[i]}";
            ConfigureTexture(path, 2048, new Vector2(0.5f, 0.5f), TextureImporterFormat.ASTC_6x6);
            mapSprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 3. Wire references into Main.unity BattleGame component so builds don't need Editor AssetDatabase
        WireMainScene(prefabs, arenaSprites, mapSprites);

        Debug.Log("PaperAssetBuilder selesai: 20 sprite karakter, 4 SpriteAtlas, 5 layer arena, 3 lembar peta Jawa, 4 prefab PaperPuppet, dan Main.unity diperbarui.");
    }

    [MenuItem("Game Word Block/Impor Peta Jawa (TASK-006)")]
    public static void ImportJavaMapOnly()
    {
        AssetDatabase.Refresh();
        var mapSprites = new Sprite[MapTileFiles.Length];
        for (int i = 0; i < MapTileFiles.Length; i++)
        {
            string path = $"{PaperArtRoot}/Peta/{MapTileFiles[i]}";
            ConfigureTexture(path, 2048, new Vector2(0.5f, 0.5f), TextureImporterFormat.ASTC_6x6);
            mapSprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (File.Exists(MainScenePath))
        {
            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            var bg = Object.FindAnyObjectByType<BattleGame>();
            if (bg != null)
            {
                var so = new SerializedObject(bg);
                WireSpriteArray(so, "mapTileSprites", mapSprites);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(bg);
                EditorSceneManager.SaveScene(scene);
            }
        }
        Debug.Log("ImportJavaMapOnly selesai: 3 lembar peta Jawa (Max Size 2048, ASTC_6x6) terimpor dan tersambung ke Main.unity.");
    }

    // TASK-009: salin art layar pilot Banten dari ArtSource/banten ke Resources/Banten (dimuat lewat Resources.Load).
    const string BantenResRoot = "Assets/_Game/Resources/Banten";
    static readonly (string src, int maxSize)[] BantenArt =
    {
        ("komik/komik_banten_1.png", 2048), ("komik/komik_banten_2.png", 2048), ("komik/komik_banten_3.png", 2048),
        ("komik/komik_banten_4.png", 2048), ("komik/komik_banten_5.png", 2048), ("komik/komik_banten_6.png", 2048),
        ("komik/komik_akhir_banten.png", 2048),
        ("peta/peta_banten.png", 2048), ("peta/peta_indonesia.png", 2048),
        ("ikon/rumah_sulah_nyanda.png", 1024), ("ikon/tas_pusaka.png", 1024),
        ("ikon/keris_aksara.png", 256), ("ikon/golok_ciomas.png", 256),
        ("ikon/jamu_sehat.png", 256), ("ikon/daun_sirih.png", 256), ("ikon/sambal_pedas.png", 256),
        ("cutouts/macan_01_standby.png", 256),
        ("cutouts/topeng_robek_1.png", 256), ("cutouts/topeng_robek_2.png", 256), ("cutouts/topeng_robek_3.png", 256),
    };
    static readonly string[] BantenData = { "peta/peta_banten_data.json", "peta/peta_indonesia_data.json" };

    [MenuItem("Game Word Block/Impor Art Banten (TASK-009)")]
    public static void ImportBantenArt()
    {
        string srcRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ArtSource", "banten"));
        Directory.CreateDirectory(BantenResRoot);
        File.WriteAllText(Path.Combine(BantenResRoot, ".gitattributes"),
            "# small art kept as plain git blobs (LFS host unreachable from the cloud session)\n*.png -filter -diff -merge binary\n");
        foreach (var (src, _) in BantenArt)
            File.Copy(Path.Combine(srcRoot, src), Path.Combine(BantenResRoot, Path.GetFileName(src)), true);
        foreach (var src in BantenData)
            File.Copy(Path.Combine(srcRoot, src), Path.Combine(BantenResRoot, Path.GetFileName(src)), true);
        AssetDatabase.Refresh();

        foreach (var (src, maxSize) in BantenArt)
            ConfigureTexture($"{BantenResRoot}/{Path.GetFileName(src)}", maxSize, new Vector2(0.5f, 0.5f), TextureImporterFormat.ASTC_6x6);
        AssetDatabase.SaveAssets();
        Debug.Log($"ImportBantenArt selesai: {BantenArt.Length} PNG + {BantenData.Length} JSON di {BantenResRoot}.");
    }

    static void ConfigureTexture(string assetPath, int maxSize, Vector2 pivot, TextureImporterFormat androidFmt)
    {
        var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (imp == null)
        {
            Debug.LogWarning($"PaperAssetBuilder: Texture tidak ditemukan di {assetPath}");
            return;
        }

        bool dirty = false;
        if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
        if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
        if (imp.maxTextureSize != maxSize) { imp.maxTextureSize = maxSize; dirty = true; }
        if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
        if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; dirty = true; }
        if (imp.wrapMode != TextureWrapMode.Clamp) { imp.wrapMode = TextureWrapMode.Clamp; dirty = true; }
        if (imp.filterMode != FilterMode.Bilinear) { imp.filterMode = FilterMode.Bilinear; dirty = true; }

        var settings = new TextureImporterSettings();
        imp.ReadTextureSettings(settings);
        if (settings.spriteAlignment != (int)SpriteAlignment.Custom ||
            Vector2.Distance(settings.spritePivot, pivot) > 0.001f ||
            settings.spriteMeshType != SpriteMeshType.FullRect)
        {
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(settings);
            dirty = true;
        }

        var android = imp.GetPlatformTextureSettings("Android");
        if (!android.overridden || android.maxTextureSize != maxSize || android.format != androidFmt)
        {
            android.overridden = true;
            android.maxTextureSize = maxSize;
            android.format = androidFmt;
            android.compressionQuality = 50;
            imp.SetPlatformTextureSettings(android);
            dirty = true;
        }

        if (dirty) imp.SaveAndReimport();
    }

    static void CreateCharacterAtlas(string charName, string dir, Sprite[] sprites)
    {
        string atlasPath = $"{dir}/{charName}Atlas.spriteatlasv2";
        var atlas = new SpriteAtlasAsset();

        var packables = new Object[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) packables[i] = sprites[i];
        atlas.Add(packables);

        SpriteAtlasAsset.Save(atlas, atlasPath);
        AssetDatabase.ImportAsset(atlasPath);

        var importer = AssetImporter.GetAtPath(atlasPath) as SpriteAtlasImporter;
        if (importer != null)
        {
            importer.packingSettings = new SpriteAtlasPackingSettings
            {
                blockOffset = 1,
                enableRotation = false,
                enableTightPacking = false,
                enableAlphaDilation = true,
                padding = 4
            };
            importer.textureSettings = new SpriteAtlasTextureSettings
            {
                readable = false,
                generateMipMaps = false,
                sRGB = true,
                filterMode = FilterMode.Bilinear
            };
            importer.SetPlatformSettings(new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_6x6,
                compressionQuality = 50
            });
            importer.SaveAndReimport();
        }
    }

    static GameObject CreateCharacterPrefab(CharDef def, Sprite[] sprites, int origCropW, int origCropH)
    {
        // Compute exact proportional display size in arena pixels from original 1024x1024 crop dimensions
        float pxPer1024 = def.WorldFrame * ArenaPxPerWorldUnit;
        float dispW = Mathf.Round((origCropW / 1024f) * pxPer1024);
        float dispH = Mathf.Round((origCropH / 1024f) * pxPer1024);

        var go = new GameObject(def.Name, typeof(RectTransform), typeof(CanvasGroup), typeof(PaperPuppet));
        var puppet = go.GetComponent<PaperPuppet>();
        puppet.standby = sprites[0];
        puppet.serang = sprites[1];
        puppet.kena = sprites[2];
        puppet.jurus = sprites[3];
        puppet.kalah = sprites[4];
        puppet.displaySize = new Vector2(dispW, dispH);
        puppet.groundShadowWidth = Mathf.Round(dispW * def.ShadowWidthFrac);
        puppet.groundShadowHeight = Mathf.Round(Mathf.Clamp(dispW * 0.11f, 24f, 44f));
        puppet.facingSign = def.FacingSign;
        puppet.EnsureHierarchy();
        puppet.SetPose(PaperPuppet.Pose.Standby, false);

        string prefabPath = $"{PaperPrefabRoot}/{def.Name}.prefab";
        var saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        return saved;
    }

    static void WireMainScene(GameObject[] prefabs, Sprite[] arenaSprites, Sprite[] mapSprites)
    {
        if (!File.Exists(MainScenePath)) return;
        var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        var bg = Object.FindAnyObjectByType<BattleGame>();
        if (bg == null)
        {
            var host = new GameObject("BattleGame");
            bg = host.AddComponent<BattleGame>();
        }

        var so = new SerializedObject(bg);
        SetObjProp(so, "heroPaperPrefab", prefabs[3]);
        SetObjProp(so, "tuyulPaperPrefab", prefabs[0]);
        SetObjProp(so, "genderuwoPaperPrefab", prefabs[1]);
        SetObjProp(so, "butoPaperPrefab", prefabs[2]);

        WireSpriteArray(so, "arenaLayerSprites", arenaSprites);
        WireSpriteArray(so, "mapTileSprites", mapSprites);

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(bg);
        EditorSceneManager.SaveScene(scene);
    }

    static void WireSpriteArray(SerializedObject so, string propName, Sprite[] sprites)
    {
        var prop = so.FindProperty(propName);
        if (prop == null || sprites == null) return;
        prop.arraySize = sprites.Length;
        for (int i = 0; i < sprites.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
    }

    static void SetObjProp(SerializedObject so, string propName, Object val)
    {
        var p = so.FindProperty(propName);
        if (p != null) p.objectReferenceValue = val;
    }

    // Read true PNG pixel width & height from PNG IHDR header (independent of Unity maxTextureSize scaling)
    static void ReadPngDimensions(string assetPath, out int w, out int h)
    {
        w = 512; h = 512;
        if (!File.Exists(assetPath)) return;
        byte[] header = new byte[24];
        using (var fs = File.OpenRead(assetPath))
        {
            if (fs.Read(header, 0, 24) < 24) return;
        }
        w = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
        h = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
    }
}
