using Microsoft.CommandPalette.Extensions;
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
        if (!ShellHelpers.OpenInShell("pwsh.exe", "-NoExit", _projectPath))
        {
            ShellHelpers.OpenInShell("powershell.exe", "-NoExit", _projectPath);
        }
        return CommandResult.Dismiss();
    }


}
