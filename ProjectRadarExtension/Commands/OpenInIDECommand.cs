using Microsoft.CommandPalette.Extensions.Toolkit;
using ProjectRadarExtension.Config;
using ProjectRadarExtension.Models;
using ProjectRadarExtension.Services;
using System;
using System.IO;
using System.Linq;

namespace ProjectRadarExtension.Commands;

internal sealed partial class OpenInIDECommand : InvokableCommand
{
    private readonly string _projectPath;

    private readonly IdeMarker _marker;

    public OpenInIDECommand(string projectPath, IdeMarker ideMarker)
    {
        _projectPath = projectPath;
        _marker = ideMarker;
        Name = $"Open in {ideMarker.FullName}";
    }

    public override CommandResult Invoke()
    {
        (string File, string? Args)? target = _marker.Ide switch
        {
            Ide.VsCode => ("code", $"\"{_projectPath}\""),
            Ide.VisualStudio => FindFile(_marker.Extensions) is { } sln ? (sln, null) : null,
            // TODO: add configurable setting for JetBrains launcher paths (rider/idea only work with Toolbox shell scripts enabled).
            Ide.JetBrains => FindFile(IdeMarkers.Get(Ide.VisualStudio).Extensions) is { } sln
                ? ("rider", $"\"{sln}\"")
                : ("idea", $"\"{_projectPath}\""),
            // TODO: add configurable setting for the Godot executable path, fall back to "godot" on PATH when empty.
            Ide.Godot => ("godot", $"-e --path \"{_projectPath}\""),
            Ide.Cursor => ("cursor", $"\"{_projectPath}\""),
            _ => null,
        };

        if (target is null)
            return CommandResult.ShowToast($"Nothing to open in {_marker.FullName}");

        bool opened = ShellHelpers.OpenInShell(target.Value.File, target.Value.Args);

        return opened ? CommandResult.Dismiss() : CommandResult.ShowToast($"Couldn't open {_marker.FullName}");
    }

    private string? FindFile(string[] extensions)
    {
        EnumerationOptions options = new()
        {
            RecurseSubdirectories = true,
            MaxRecursionDepth = IdeDetector.MaxDepth,
            IgnoreInaccessible = true,
        };

        return Directory.EnumerateFiles(_projectPath, "*", options)
            .FirstOrDefault(f => extensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase));
    }
}
