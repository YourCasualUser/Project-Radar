using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace RepoRadarExtension.Services
{
    internal class GitBranchReader
    {
        private const string RefPrefix = "ref: refs/heads/";
        private const string GitDirPrefix = "gitdir";
        private const string Unknown = "unknown";

        public static string ReadBranch(string repoPath)
        {
            try
            {
                string? gitDir = ResolveGitDir(repoPath);
                if (gitDir is null) return Unknown;

                string head = File.ReadAllText(Path.Combine(gitDir, "HEAD")).Trim();

                if (head.StartsWith(RefPrefix, StringComparison.Ordinal))
                    return head[RefPrefix.Length..];

                if (head.Length >= 7)
                    return $"detached @ {head[..7]}";

                return Unknown;
            }
            catch (IOException) { return Unknown; }
            catch (UnauthorizedAccessException) { return Unknown; }
        }

        private static string? ResolveGitDir(string repoPath)
        {
            string dotGit = Path.Combine(repoPath, ".git");

            if (Directory.Exists(dotGit)) return dotGit;
            if (!File.Exists(dotGit)) return null;

            string line = File.ReadAllText(dotGit).Trim();
            if (!line.StartsWith(GitDirPrefix, StringComparison.Ordinal)) return null;

            string target = line[GitDirPrefix.Length..].Trim();
            return Path.GetFullPath(target, repoPath);
        }
    }
}
