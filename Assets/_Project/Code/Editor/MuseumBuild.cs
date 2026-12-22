using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MuseumBuild
{
    public const string ScenePath = "Assets/Scenes/Exhibition.unity";

    [MenuItem("Museum/Create or Open Exhibition")]
    public static void OpenExhibition()
    {
        if (!System.IO.File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Museum Restoration").AddComponent<MuseumGame>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        else
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/MuseumBase.mat") == null)
            AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/MuseumBase.mat");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    [MenuItem("Museum/Build Windows Prototype")]
    public static void BuildWindows()
    {
        OpenExhibition();
        PlayerSettings.productName = "Museum Restoration";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        string destination = Environment.GetEnvironmentVariable("MUSEUM_OUTPUT") ?? "Builds/Windows";
        System.IO.Directory.CreateDirectory(destination);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = System.IO.Path.Combine(destination, "MuseumRestoration.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Museum build failed: {report.summary.result}");
        Debug.Log("MUSEUM_BUILD_OK");
    }
}
