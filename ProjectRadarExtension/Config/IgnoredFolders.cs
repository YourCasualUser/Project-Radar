using System;
using System.Collections.Generic;

namespace ProjectRadarExtension.Config;

internal static class IgnoredFolders
{
    public static readonly HashSet<string> Common = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "node_modules", "bin", "obj", "target", "dist", "build", "vendor", ".venv", "venv"
    };

    public static readonly HashSet<string> ProjectScanning = new HashSet<string>(Common, StringComparer.OrdinalIgnoreCase)
    {
        "AppData",
    };

    public static readonly HashSet<string> IdeDetector = new HashSet<string>(Common, StringComparer.OrdinalIgnoreCase)
    {
        ".git",
    };
}
