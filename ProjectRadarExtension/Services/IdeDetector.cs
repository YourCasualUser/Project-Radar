using ProjectRadarExtension.Config;
using ProjectRadarExtension.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ProjectRadarExtension.Services;

internal static class IdeDetector
{
    public const int MaxDepth = 2;
    public static Ide DetectHere(string directory) => MatchMarker(directory);
    public static Ide Detect(string directory, int maxDepth = MaxDepth)
    {
        return Search(directory, 0, maxDepth);
    }


    private static Ide Search(string directory, int depth, int maxDepth)
    {
        Ide ides = Ide.None;
        if (depth > maxDepth) return ides;

        try
        {
            ides = MatchMarker(directory);

            foreach (string subDirectory in Directory.EnumerateDirectories(directory))
            {
                string folderName = Path.GetFileName(subDirectory);
                if (folderName.StartsWith('.') || IgnoredFolders.IdeDetector.Contains(folderName)) continue;

                ides |= Search(subDirectory, depth + 1, maxDepth);
            }

            return ides;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return ides;
        }
    }

    private static Ide MatchMarker(string directory)
    {

        Ide found = Ide.None;
        try
        {
            HashSet<string> folderNames = new HashSet<string>(Directory.EnumerateDirectories(directory).Select(d => Path.GetFileName(d)), StringComparer.OrdinalIgnoreCase);
            HashSet<string> fileExtensions = new HashSet<string>(Directory.EnumerateFiles(directory).Select(f => Path.GetExtension(f)), StringComparer.OrdinalIgnoreCase);

            foreach (IdeMarker marker in IdeMarkers.All)
            {
                if (marker.Folders.Any(folderNames.Contains) || marker.Extensions.Any(fileExtensions.Contains)) found |= marker.Ide;
            }
            return found;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return found;
        }
    }
}
