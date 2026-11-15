// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using ProjectRadarExtension.Models;
using ProjectRadarExtension.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ProjectRadarExtension;

internal sealed partial class ProjectRadarExtensionPage : ListPage
{
    public ProjectRadarExtensionPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Project Radar";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        try
        {
            List<ProjectInfo> projects = ReadProjects().GetAwaiter().GetResult();

            List<IListItem> items = new();
            foreach (var project in projects)
            {
                items.Add(ToListItem(project));
            }
            return items.ToArray();
        }
        catch (Exception ex)
        {
            return [new ListItem(new NoOpCommand()) { Title = ex.Message }];
        }
    }

    private static async Task<List<ProjectInfo>> ReadProjects()
    {
        string repoRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos");
        string[] repos = Directory.GetDirectories(repoRoot);

        List<ProjectInfo> projects = new List<ProjectInfo>();

        foreach (string repo in repos)
        {
            string name = Path.GetFileName(Path.TrimEndingDirectorySeparator(repo));
            BranchInfo branch = await GitBranchReader.ReadBranchAsync(repo);
            Ide ides = IdeDetector.Detect(repo);
            projects.Add(new ProjectInfo(name, repo, branch, ides));
        }
        return projects;
    }

    private static ListItem ToListItem(ProjectInfo project)
    {
        List<Tag> tags = new List<Tag>();

        tags.Add(new Tag(project.Branch.Branch));

        if (project.Ides.HasFlag(Ide.VsCode))
            tags.Add(new Tag("VS Code"));

        if (project.Ides.HasFlag(Ide.VisualStudio))
            tags.Add(new Tag("Visual Studio"));

        return new ListItem(new NoOpCommand())
        {
            Title = project.Name,
            Subtitle = project.Path,
            Tags = tags.ToArray(),
        };
    }
}
