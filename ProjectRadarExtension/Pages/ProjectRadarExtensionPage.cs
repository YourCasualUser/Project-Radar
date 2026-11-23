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
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        // TODO: add configurable setting to change path to search projects.
        string repoRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos");
        List<string> repos = ProjectScanner.ScanForProjects(repoRoot);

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


        if (project.Ides.HasFlag(Ide.VsCode))
            tags.Add(new Tag("VSC"));

        if (project.Ides.HasFlag(Ide.VisualStudio))
            tags.Add(new Tag("VS"));

        List<IDetailsElement> metadata =
        [
            new DetailsElement()
            {
                Key = "IDE",
                Data = new DetailsLink() { Text = project.Ides.ToString() }
            },
        ];

        if (project.Branch is { Branch: { } branch } git)
        {
            tags.Add(new Tag(branch));

            metadata.Add(new DetailsElement() { Key = "Git", Data = new DetailsSeparator() });
            metadata.Add(new DetailsElement() { Key = "Branch", Data = new DetailsLink() { Text = branch } });

            if (git.CommitHash is not null)
                metadata.Add(new DetailsElement()
                {
                    Key = "Last commit",
                    Data = new DetailsLink() { Text = $"{git.CommitHash} - {git.CommitSubject}" }
                });

            if (git.CommitDate is { } date)
                metadata.Add(new DetailsElement()
                {
                    Key = "Committed",
                    Data = new DetailsLink() { Text = date.LocalDateTime.ToString("g") }
                });

            if (git.ChangedFiles is { } changed)
                metadata.Add(new DetailsElement()
                {
                    Key = "Changes",
                    Data = new DetailsLink() { Text = changed == 0 ? "No Changes" : $"{changed} changed files" }
                });
        }

        return new ListItem(new NoOpCommand())
        {
            Title = project.Name,
            Subtitle = project.Path,
            Tags = tags.ToArray(),
            Details = new Details()
            {
                Title = project.Name,
                Metadata = metadata.ToArray(),
            }
        };
    }
}
