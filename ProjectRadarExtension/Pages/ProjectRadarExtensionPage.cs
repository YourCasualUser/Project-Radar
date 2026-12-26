// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using ProjectRadarExtension.Commands;
using ProjectRadarExtension.Config;
using ProjectRadarExtension.Models;
using ProjectRadarExtension.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Media.SpeechRecognition;
using Windows.Storage.Provider;
using static Microsoft.CommandPalette.Extensions.Toolkit.ColorHelpers;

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
        List<string> ideNames = new List<string>();
        List<IDetailsElement> metadata = new List<IDetailsElement>();
        List<CommandContextItem> commands = new List<CommandContextItem>();

        if (project.Branch is { Branch: { } branch } git)
        {
            Tag branchTag = new Tag(branch);
            if (branch is "master" or "main") branchTag.Background = FromRgb(35, 134, 54);

            tags.Add(branchTag);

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

        foreach (IdeMarker marker in IdeMarkers.All)
        {
            if (!project.Ides.HasFlag(marker.Ide)) continue;
            tags.Add(new Tag(marker.ShortName) { Background = marker.BackgroundColor});
            ideNames.Add(marker.FullName);

            commands.Add(new CommandContextItem(new OpenInIDECommand(project.Path, marker)));
        }

        metadata.Insert(0, new DetailsElement()
        {
            Key = "IDE",
            Data = new DetailsLink() { Text = ideNames.Count == 0 ? "None detected" : string.Join(", ", ideNames) }
        });

        OpenUrlCommand openFolder = new OpenUrlCommand(project.Path);
        bool hasIde = commands.Count > 0;
        ICommand primary = hasIde ? commands[0].Command : openFolder;

        return new ListItem(primary)
        {
            Title = project.Name,
            Subtitle = project.Path,
            Tags = tags.ToArray(),
            Details = new Details()
            {
                Title = project.Name,
                Metadata = metadata.ToArray(),
            },
            MoreCommands = [
                ..hasIde ? [new CommandContextItem(openFolder)  { Title = "Open Project Folder", Icon = new IconInfo("\uEC50")  }] : Array.Empty<CommandContextItem>(), 
                new CommandContextItem(new OpenInTerminal(project.Path)),
                ..commands.Skip(1)
            ]
        };
    }
}
 