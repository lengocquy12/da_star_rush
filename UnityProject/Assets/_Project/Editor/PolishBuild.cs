using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Builds the checked-in scenes as-is. Never regenerate scenes or replace an existing game.
public static class PolishBuild
{
    public static void Prepare() => RushSetup.Validate();
    public static void TestBuild() => Build(true);

    [MenuItem("Star Rush/Build Windows")]
    public static void Windows() => Build(false);

    static void Build(bool review)
    {
        RushSetup.Validate();
        var root = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (root != null && !Directory.Exists(Path.Combine(root.FullName, ".git"))
               && !File.Exists(Path.Combine(root.FullName, ".git")))
            root = root.Parent;
        string repo = root?.FullName ?? Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
        string parent = Path.Combine(repo, review ? "TestResults/Windows" : "Builds/Windows");
        string version = "StarRush_Polish_v" + PlayerSettings.bundleVersion;
        if (version.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new InvalidOperationException("Unsafe application version");
        string directory = Path.Combine(parent, version);
        for (int i = 2; Directory.Exists(directory) || File.Exists(directory); i++)
            directory = Path.Combine(parent, version + "-" + i);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "StarRush.exe");
        var report = BuildPipeline.BuildPlayer(RushSetup.ScenePaths, path,
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        var summary = report.summary;
        if (summary.result != BuildResult.Succeeded || summary.totalErrors != 0 || !File.Exists(path))
            throw new Exception($"Windows build failed ({summary.result}, errors={summary.totalErrors})");
        Debug.Log($"STAR_RUSH Win64 {path} bytes={summary.totalSize} errors={summary.totalErrors} warnings={summary.totalWarnings}");
    }
}
