using System;
using System.Collections.Generic;
using System.IO;
using System.Text;


namespace ProjectRadarExtension.Services
{
    internal static class RepoScanner
    {
        public static List<string> ScanForGitRepos(string sourceDirectory, int maxDepth = 4, string repoRegex = ".git")
        {
            List<string> repos = new();
            Scan(sourceDirectory, 0, maxDepth, repos);
            return repos;

        }

        private static void Scan(string directory, int depth, int maxDepth, List<string> repos)
        {

        }

    }
}
