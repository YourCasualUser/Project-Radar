using ProjectRadarExtension.Config;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;


namespace ProjectRadarExtension.Services;

internal static class ProjectScanner
{

    private static readonly HashSet<string> MarkerFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        "package.json", "Cargo.toml", "go.mod", "pyproject.toml", "requirements.txt",
        "pom.xml", "build.gradle", "build.gradle.kts", "CMakeLists.txt", "composer.json", "Gemfile"
    };

    private static readonly HashSet<string> MarkerExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".sln", ".slnx", ".csproj", ".fsproj", ".vbproj", ".vcxproj"
    };

    public static List<string> ScanForProjects(string sourceDirectory, int maxDepth = 4)
    {
        List<string> projects = new();
        Scan(sourceDirectory, 0, maxDepth, projects);
        return projects;

    }

    private static void Scan(string directory, int depth, int maxDepth, List<string> projects)
    {
        if (depth > maxDepth) return;

        try
        {
            if (IsProjectRoot(directory))
            {
                projects.Add(directory);
                return;
            }

            foreach (string subDirectory in Directory.EnumerateDirectories(directory))
            {
                string folderName = Path.GetFileName(subDirectory);

                if (IgnoredFolders.ProjectScanning.Contains(folderName) ||) continue;

                Scan(subDirectory, depth + 1, maxDepth, projects);
            }
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return;
        }
    }


    private static bool SkipForScanning(string folderName) => folderName.StartsWith('.') || IgnoredFolders.ProjectScanning.Contains(folderName);
    private static bool IsProjectRoot(string directory)
    {
        if (IsGitProject(directory)) return true;

        foreach (string file in Directory.EnumerateFiles(directory))
        {
            string name = Path.GetFileName(file);
            if (MarkerFiles.Contains(name) || MarkerExtensions.Contains(Path.GetExtension(name)))
                return true;
        }
        return false;
    }

    private static bool IsGitProject(string directory)
    {
        string gitPath = Path.Combine(directory, ".git");
        return Directory.Exists(gitPath) || File.Exists(gitPath);
    }

}
