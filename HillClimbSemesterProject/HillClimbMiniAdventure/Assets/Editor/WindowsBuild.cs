using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Menu item that builds the Windows x64 game next to the project folder.
public static class WindowsBuild
{
    [MenuItem("Hill Climb/Build Windows x64")]
    public static void Build()
    {
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Select(scene => scene.path).ToArray(),
            locationPathName = "../WindowsBuild/HillClimbMiniAdventure.exe",
            target = BuildTarget.StandaloneWindows64
        });
        Debug.Log("AUTHORING build " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
    }
}
