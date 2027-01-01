using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using ProjectRadarExtension.Config;
using System.Collections.Generic;

namespace ProjectRadarExtension.Filtering;

internal sealed partial class ProjectFilter : Filters
{
    public const string AllId = "all";
    public const string NoneId = "none";
    public const string Git = "git";
    public const string NoGit = "noGit";

    public ProjectFilter()
    {
        CurrentFilterId = AllId;
    }

    public override IFilterItem[] GetFilters()
    {
        List<IFilterItem> filters = 
        [
            new Filter() { Id = AllId, Name = "All", Icon = new IconInfo("\uE71C") },
            new Separator(),
        ];

        foreach (IdeMarker marker in IdeMarkers.All)
            filters.Add(new Filter() { Id = marker.Ide.ToString(), Name = marker.FullName });

        filters.Add(new Separator());
        filters.Add(new Filter() { Id = NoneId, Name = "Folder" });

        filters.Add(new Separator());
        filters.Add(new Filter() { Id = Git, Name = "Git" });
        filters.Add(new Filter() { Id = NoGit, Name = "No Git" });
        filters.Add(new Separator());

        return filters.ToArray();
    }
}
