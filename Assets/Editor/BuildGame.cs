using UnityEditor;

public static class BuildGame
{
    [MenuItem("Game/Build Windows")]
    static void Build()
    {
        System.IO.Directory.CreateDirectory("Build");
        BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Main.unity" },
            "Build/UgolekScene.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
    }
}

