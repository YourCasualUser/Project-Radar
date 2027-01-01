namespace ProjectRadarExtension.Models;

internal sealed record ProjectInfo(string Name, string Path, BranchInfo? Branch, Ide Ides)
{
    public bool HasGit => Branch is not null;
}
