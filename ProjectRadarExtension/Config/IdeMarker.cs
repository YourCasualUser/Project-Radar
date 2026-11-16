using ProjectRadarExtension.Models;

namespace ProjectRadarExtension.Config;

internal sealed record class IdeMarker(Ide ide, string[] Folders, string[] Extensions, string ShortName, string FullName);

internal static class IdeMarkers
{
    public static readonly IdeMarker[] All =
    [
        new(Ide.VsCode, [".vscode"], [".code-workspace"], "VSC", "Visual Studio Code"),
        new(Ide.VisualStudio, [".vs"], [".sln", ".slnx"], "VS", "Visual Studio"),
        new(Ide.JetBrains, [".idea"], [], "JB", "JetBrains"),
        new(Ide.Cursor, [".cursor"], [], "Cursor", "Cursor"),
        new(Ide.Godot, [".godot"], [".godot"], "Godot", "Godot"),
    ];
}
