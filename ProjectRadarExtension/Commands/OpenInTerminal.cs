using Microsoft.CommandPalette.Extensions.Toolkit;

namespace ProjectRadarExtension.Commands;

internal sealed partial class OpenInTerminal : InvokableCommand
{
    private readonly string _projectPath;

    public OpenInTerminal(string projectPath)
    {
        _projectPath = projectPath;
        Name = "Open in Terminal";
        Icon = new IconInfo("\uE756");
    }
    public override CommandResult Invoke()
    {
        bool opened = ShellHelpers.OpenInShell("pwsh.exe", "-NoExit", _projectPath)
             || ShellHelpers.OpenInShell("powershell.exe", "-NoExit", _projectPath)
             || ShellHelpers.OpenInShell("cmd.exe", "/K", _projectPath);

        return opened ? CommandResult.Dismiss() : CommandResult.ShowToast("Couldn't open a terminal");
    }
}
