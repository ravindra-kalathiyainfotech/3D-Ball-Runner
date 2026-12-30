using System;
using System.IO;
using System.Linq;
using BallRunner.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BallRunner.EditorTools
{
    public static class BallRunnerBuildScript
    {
        [MenuItem("BallRunner/4. Build macOS Standalone")]
        public static void BuildMacOS()
        {
            string buildDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "macOS"));
            if (!Directory.Exists(buildDir)) Directory.CreateDirectory(buildDir);
            string exePath = Path.Combine(buildDir, "BallRunner.app");

            var scenes = new[]
            {
                $"Assets/Scenes/{GameConstants.SceneMainMenu}.unity",
                $"Assets/Scenes/{GameConstants.SceneLevelSelection}.unity",
                $"Assets/Scenes/{GameConstants.SceneGameplay}.unity",
                $"Assets/Scenes/{GameConstants.SceneGameOver}.unity",
                $"Assets/Scenes/{GameConstants.SceneLevelComplete}.unity"
            };

            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BallRunner] macOS Build SUCCEEDED: {exePath} ({summary.totalSize / (1024f * 1024f):0.1} MB)");
            }
            else
            {
                Debug.LogError($"[BallRunner] macOS Build FAILED: {summary.result} (Errors: {summary.totalErrors})");
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
            }
        }
    }
}
