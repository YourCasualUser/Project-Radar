using ProjectRadarExtension.Models;

namespace ProjectRadarExtension.Config;

internal sealed record class IdeMarker(Ide ide, string[] Folders, string[] Extensions);

internal static class IdeMarkers
{
    public static readonly IdeMarker[] All =
    [
        new(Ide.VsCode, [".vscode"], [".code-workspace"]),
        new(Ide.VisualStudio, [".vs"], [".sln", ".slnx"]),
        new(Ide.JetBrains, [".idea"], []),
        new(Ide.Cursor, [".cursor"], []),
        new(Ide.Godot, [".godot"], [".godot"]),
    ];
}
