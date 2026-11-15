using GitReader;
using GitReader.Structures;
using ProjectRadarExtension.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ProjectRadarExtension.Services
{
    internal static class GitBranchReader
    {
        public static async Task<BranchInfo> ReadBranchAsync(string repoPath, bool includeStatus = false)
        {
            string dotGit = Path.Combine(repoPath, ".git");
            if (!Directory.Exists(dotGit) && !File.Exists(dotGit))
                return BranchInfo.Unknown;

            try
            {
                using StructuredRepository repo = await Repository.Factory.OpenStructureAsync(repoPath);

                if (repo.Head is not { } head)
                    return BranchInfo.Unknown;

                Commit commit = await head.GetHeadCommitAsync();

                int? changedFiles = null;
                if (includeStatus)
                {
                    WorkingDirectoryStatus status = await repo.GetWorkingDirectoryStatusAsync();
                    changedFiles = status.StagedFiles.Count + status.UnstagedFiles.Count + status.UntrackedFiles.Count;
                } 

                return new BranchInfo(
                    head.Name,
                    commit.Hash.ToString()[..7],
                    commit.Subject,
                    commit.Committer.Date,
                    changedFiles);
            }
            catch (Exception ex) when (ex is IOException
                                          or UnauthorizedAccessException
                                          or InvalidDataException
                                          or InvalidOperationException)
            {
                return BranchInfo.Unknown;
            }
        }
    }
}
