using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the game from the command line, e.g.:
// Unity -batchmode -quit -projectPath . -executeMethod BuildScript.BuildMac
public static class BuildScript
{
    static string[] Scenes => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

    [MenuItem("Build/macOS")]
    public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Builds/macOS/CarrotDefense.app");

    [MenuItem("Build/Windows")]
    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/CarrotDefense.exe");

    static void Build(BuildTarget target, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        BuildReport report = BuildPipeline.BuildPlayer(Scenes, path, target, BuildOptions.None);
        Debug.Log($"Build {target}: {report.summary.result}, {report.summary.totalErrors} errors, output: {path}");
        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
