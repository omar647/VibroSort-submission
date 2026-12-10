using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildApk
{
    const string RequestFile = "Builds/build.request";
    const string ScenePath = "Assets/Vibro Sort Game/Scenes/Game.unity";
    static double nextCheck;

    [InitializeOnLoadMethod]
    static void Watch() => EditorApplication.update += BuildOnRequest;

    static void BuildOnRequest()
    {
        if (EditorApplication.timeSinceStartup < nextCheck) return;
        nextCheck = EditorApplication.timeSinceStartup + 2;
        if (!File.Exists(RequestFile) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        AssetDatabase.Refresh();
        if (EditorApplication.isCompiling) return;
        bool debug = File.ReadAllText(RequestFile).Trim() == "debug";
        File.Delete(RequestFile);
        if (debug) BuildDebug(); else Build();
    }

    [MenuItem("VibroSort/Build APK")]
    public static void Build() => BuildTo("Builds/VibroSort.apk");

    [MenuItem("VibroSort/Build Debug APK (lights on)")]
    public static void BuildDebug()
    {
        SetLightsOut(true);
        try { BuildTo("Builds/VibroSort-debug.apk"); }
        finally { SetLightsOut(false); }
    }

    static void SetLightsOut(bool debugWithoutLightsout)
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        foreach (Scoreboard sb in Object.FindObjectsOfType<Scoreboard>()) sb.debugWithoutLightsout = debugWithoutLightsout;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildTo(string path)
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = path,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        Debug.Log("BUILD RESULT: " + path + " " + report.summary.result + " size=" + report.summary.totalSize);
        if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
