// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using static Microsoft.CommandPalette.Extensions.Toolkit.ColorHelpers;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Microsoft.CommandPalette.Extensions;
using ProjectRadarExtension.Services;
using ProjectRadarExtension.Commands;
using ProjectRadarExtension.Config;
using ProjectRadarExtension.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.System;
using System.Linq;
using System.IO;
using System;
using ProjectRadarExtension.Filtering;

namespace ProjectRadarExtension;

internal sealed partial class ProjectRadarExtensionPage : ListPage
{
    private readonly CommandContextItem _refreshItem;
    private (ProjectInfo? Project, IListItem Items)[] _items = [];
    private Task? _scanTask;
    private bool _hasScanned;
    public ProjectRadarExtensionPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Project Radar";
        Name = "Open"; 
        _refreshItem = new CommandContextItem(
            new AnonymousCommand(() => StartScan(force: true))
            {
                Name = "Refresh",
                Icon = new IconInfo("\uE72C"),
                Result = CommandResult.KeepOpen(),

            })
        {
            RequestedShortcut = new KeyChord { Vkey = (int)VirtualKey.F5 }
        };

        EmptyContent = new CommandContextItem(_refreshItem.Command!)
        {
            Title = "No matching projects found",
            Subtitle = "Double-click or press Enter to refresh the list.",
            Icon = new IconInfo("\uE721"),
        };

        ProjectFilter filters = new();
        filters.PropChanged += (_, _) => RaiseItemsChanged();
        Filters = filters;
    }

    public override IListItem[] GetItems()
    {
        StartScan();

        string? id = Filters?.CurrentFilterId;

        return _items.Where(i => i.Project is null || id switch
        {
            null or ProjectFilter.AllId => true,
            ProjectFilter.NoneId => i.Project.Ides == Ide.None,
            ProjectFilter.Git => i.Project.HasGit,
            ProjectFilter.NoGit => !i.Project.HasGit,
            _ => Enum.TryParse(id, out Ide ide) && i.Project.Ides.HasFlag(ide),
        })
        .Select(i => i.Items)
        .ToArray();
    }

    private void StartScan(bool force = false)
    {
        if (_hasScanned && !force) return;
        if (_scanTask?.IsCompleted == false) return;

        _hasScanned = true;
        IsLoading = true;
        _scanTask = Task.Run(async () =>
        {
            try
            {
                ProjectInfo[] projects = await ReadProjects();
                _items = projects.Select(p => ((ProjectInfo?)p, (IListItem)ToListItem(p))).ToArray();

                if (force)
                    new ToastStatusMessage($"{projects.Length} project{(projects.Length == 1 ? "" : "s")} loaded").Show();
            }
            catch (Exception ex)
            {
                _items = [(null, new ListItem(new NoOpCommand()) { Title = ex.Message })];

                if (force)
                    new ToastStatusMessage($"Refresh failed: {ex.Message}").Show();
            }
            finally
            {
                RaiseItemsChanged();
                IsLoading = false;
            }
        });
    }

    private static async Task<ProjectInfo[]> ReadProjects()
    {
        // TODO: add configurable setting to change path to search projects.
        string repoRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos");
        List<string> repos = ProjectScanner.ScanForProjects(repoRoot);

        ProjectInfo[] projects = await Task.WhenAll(repos.Select(async repo =>
        {
            string name = Path.GetFileName(Path.TrimEndingDirectorySeparator(repo));
            BranchInfo? branch = await GitBranchReader.ReadBranchAsync(repo);
            Ide ides = IdeDetector.Detect(repo);
            return new ProjectInfo(name, repo, branch, ides);
        }));

        return projects;
    }

    private ListItem ToListItem(ProjectInfo project)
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

        if (primary is null) return new ListItem();
        return new ListItem(primary)
        {
            Title = project.Name, 
            Subtitle = project.Path,
            Icon = hasIde ? null : new IconInfo("\uE8B7"),
            Tags = tags.ToArray(),
            Details = new Details()
            {
                Title = project.Name,
                Metadata = metadata.ToArray(),
            },
            MoreCommands = BuildMoreCommands(project.Path, openFolder, commands)
        };
    }

    private IContextItem[] BuildMoreCommands(string path, ICommand openFolder, List<CommandContextItem> ideCommands)
    {
        List<IContextItem> items = new();
        items.AddRange(ideCommands.Skip(1));

        if (ideCommands.Count > 0)
            items.Add(new CommandContextItem(openFolder) { Title = "Open Project Folder", Icon = new IconInfo("\uEC50") });
        

        items.Add(new CommandContextItem(new OpenInTerminal(path)));
        items.Add(_refreshItem);

        return items.ToArray();
    }
}
 