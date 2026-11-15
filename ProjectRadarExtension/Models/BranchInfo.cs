using System;

namespace ProjectRadarExtension.Models
{
    internal sealed record BranchInfo(string? Branch, string? CommitHash, string? CommitSubject, DateTimeOffset? CommitDate, int? ChangedFiles)
    {
        public static readonly BranchInfo Unknown = new(null, null, null, null, null);
    }
}
