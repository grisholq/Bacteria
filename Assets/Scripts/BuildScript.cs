using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
#endif

public static class BuildScript
{

    public static void BuildAndroidAab()
    {
#if UNITY_EDITOR
        string[] scenes = { "Assets/Scenes/MainScene.unity" };
        string outPath = "Builds/Android/BacteriaEvolutionSim.aab";

        System.IO.Directory.CreateDirectory("Builds/Android");

        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // AAB
        EditorUserBuildSettings.buildAppBundle = true;

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log("Build succeeded: " + outPath);
            EditorApplication.Exit(0);
        }
#else
        Debug.LogError("BuildScript is editor-only.");
#endif
    }

    public static void BuildWindows64()
    {
#if UNITY_EDITOR
        string[] scenes = { "Assets/Scenes/MainScene.unity" };
        string outDir = "Builds/Windows";
        string outPath = System.IO.Path.Combine(outDir, "BacteriaEvolutionSim.exe");
        System.IO.Directory.CreateDirectory(outDir);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log("Build succeeded: " + outPath);
            EditorApplication.Exit(0);
        }
#else
        Debug.LogError("BuildScript is editor-only.");
#endif
    }
}

#if UNITY_EDITOR
/// <summary>Runs before every player build (script or Editor Build Settings): patch version +1, Android code +1.</summary>
public sealed class BumpVersionOnBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        string next = BuildVersion.NextVersion(PlayerSettings.bundleVersion);
        PlayerSettings.bundleVersion = next;
        int code = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode) + 1;
        PlayerSettings.Android.bundleVersionCode = code;
        AssetDatabase.SaveAssets();
        Debug.Log($"[BuildVersion] {next} (bundleVersionCode {code})");
    }
}
#endif
