using Microsoft.CommandPalette.Extensions;
using ProjectRadarExtension.Models;
using System.Linq;
using static Microsoft.CommandPalette.Extensions.Toolkit.ColorHelpers;

namespace ProjectRadarExtension.Config;

internal sealed record class IdeMarker(Ide Ide, string[] Folders, string[] Extensions, string? ShortName, string FullName, OptionalColor BackgroundColor);

internal static class IdeMarkers
{
    public static readonly IdeMarker[] All =
    [
        new(Ide.VsCode, [".vscode"], [".code-workspace"], "VSC", "Visual Studio Code", FromRgb(0, 122, 204)),
        new(Ide.VisualStudio, [".vs"], [".sln", ".slnx"], "VS", "Visual Studio", FromRgb(92, 45, 145)),
        new(Ide.JetBrains, [".idea"], [], "JB", "JetBrains", FromRgb(254, 49, 93)),
        new(Ide.Cursor, [".cursor"], [], "Cursor", "Cursor", FromRgb(30, 30, 30)),
        new(Ide.Godot, [".godot"], [".godot"], "Godot", "Godot", FromRgb(71, 140, 191)),
    ];
    public static IdeMarker Get(Ide ide) => All.First(m => m.Ide == ide);
}
