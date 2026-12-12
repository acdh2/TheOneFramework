using UnityEditor;

// Builds the Demonstration scene for the web, ready to upload to itch.io.
// This script is not part of the framework package: it is only for the people who maintain the framework.
// Students use TheOneFramework > Build for Web, which builds the scene that is open.
public static class WebDemoBuilder
{
    private const string DemoScene = "Assets/TheOneFramework/Examples/Scenes/Demonstration.unity";

    [MenuItem("TheOneFramework/Advanced/Build Web Demo", priority = 310)]
    public static void Build()
    {
        TheOneFramework.Editor.WebBuilder.Build(new[] { DemoScene }, "TheOneFramework Demo");
    }
}
