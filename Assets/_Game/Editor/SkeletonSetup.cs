using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// One-shot: creates Main scene with the LetterGrid and puts it first in Build Settings.
public static class SkeletonSetup
{
    const string ScenePath = "Assets/_Game/Scenes/Main.unity";

    [MenuItem("Tools/Word Game/Create Main Scene")]
    public static void CreateMainScene()
    {
        foreach (var dir in new[] { "Scenes", "Prefabs", "Art", "Data", "Audio" })
            if (!AssetDatabase.IsValidFolder("Assets/_Game/" + dir)) AssetDatabase.CreateFolder("Assets/_Game", dir);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("LetterGrid").AddComponent<LetterGrid>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }
}
