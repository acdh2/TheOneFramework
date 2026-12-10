using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the Demonstration scene for the web, ready to upload to itch.io.
// This script is not part of the framework package: it is only for the people who maintain the framework.
public static class WebDemoBuilder
{
    private const string DemoScene = "Assets/TheOneFramework/Examples/Scenes/Demonstration.unity";
    private const string OutputFolder = "Builds/WebDemo";

    [MenuItem("TheOneFramework/Advanced/Build Web Demo", priority = 310)]
    public static void Build()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Build Web Demo",
                "Web Build Support is not installed for this Unity version.\n\n" +
                "Open Unity Hub > Installs, click the gear next to this version > Add modules, and add Web Build Support.",
                "OK");
            return;
        }

        // Gzip with a fallback works on itch.io and on any other web server.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.productName = "TheOneFramework Demo";
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;

        if (Directory.Exists(OutputFolder))
        {
            Directory.Delete(OutputFolder, true);
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { DemoScene },
            locationPathName = OutputFolder,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        SwitchToDesktop();
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Web demo built in {OutputFolder} ({report.summary.totalSize / 1048576} MB). " +
                      "Zip the contents of that folder and upload the zip to itch.io as an HTML game.");
            EditorUtility.RevealInFinder(OutputFolder + "/index.html");
        }
        else
        {
            Debug.LogError($"Web demo build failed: {report.summary.result}. See the Console for the errors.");
        }
    }

    // Building for the web makes Web the active platform; this switches the editor back to the desktop.
    [MenuItem("TheOneFramework/Advanced/Switch Back To Desktop Platform", priority = 311)]
    public static void SwitchToDesktop()
    {
        BuildTarget desktop = Application.platform == RuntimePlatform.WindowsEditor
            ? BuildTarget.StandaloneWindows64
            : BuildTarget.StandaloneOSX;
        if (EditorUserBuildSettings.activeBuildTarget != desktop)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, desktop);
        }
    }
}
