using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using ProjectRadarExtension.Config;
using System.Collections.Generic;

namespace ProjectRadarExtension.Filtering;

internal sealed partial class IdeFilter : Filters
{
    public IdeFilter()
    {
        CurrentFilterId = "all";
    }

    public override IFilterItem[] GetFilters()
    {
        List<IFilterItem> filters = 
        [
            new Filter() { Id = "all", Name = "All IDEs" },
            new Separator(),
        ];

        foreach (IdeMarker marker in IdeMarkers.All)
            filters.Add(new Filter() { Id = marker.Ide.ToString(), Name = marker.FullName });

        filters.Add(new Separator());
        filters.Add(new Filter() { Id = "none", Name = "No IDE" });

        return filters.ToArray();
    }
}
