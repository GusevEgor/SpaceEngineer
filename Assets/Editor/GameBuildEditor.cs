using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class GameBuildEditor
{
    private const string BuildPath = "Builds/Windows/SpaceEngineer.exe";

    [MenuItem("Space Engineer/Build Windows Player")]
    public static void BuildWindowsPlayer()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(BuildPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/MainMenu.unity",
                "Assets/Level1.unity",
                "Assets/Level2.unity",
                "Assets/Level3.unity",
                "Assets/Final.unity"
            },
            locationPathName = BuildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("Windows build failed: " + report.summary.result);
    }
}
