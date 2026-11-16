using System;
using System.Collections.Generic;

namespace ProjectRadarExtension.Config;

internal static class IgnoredFolders
{
    public static readonly HashSet<string> Common = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "node_modules", "bin", "obj"
    };

    public static readonly HashSet<string> ProjectScanning = new HashSet<string>(Common, StringComparer.OrdinalIgnoreCase)
    {
        ".vs"
    };

    public static readonly HashSet<string> IdeDetector = new HashSet<string>(Common, StringComparer.OrdinalIgnoreCase)
    {
        ".git"
    };
}
