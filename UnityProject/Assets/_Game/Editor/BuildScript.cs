using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildScript
{
    [MenuItem("Tools/Build UI Preview APK")]
    public static void Build()
    {
        Directory.CreateDirectory("../ui-rip/Build");
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/_Game/Scenes/UiPreview.unity" },
            locationPathName = "../ui-rip/Build/game.apk",
            target = BuildTarget.Android,
            options = BuildOptions.Development
        };
        var r = BuildPipeline.BuildPlayer(opts);
        if (r.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("build fail");
            EditorApplication.Exit(1);
        }
        Debug.Log("build ok");
    }
}
