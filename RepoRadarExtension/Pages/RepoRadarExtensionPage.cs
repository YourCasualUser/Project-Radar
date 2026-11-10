// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Collections.Generic;
using RepoRadarExtension.Services;
using RepoRadarExtension.Models;

namespace RepoRadarExtension;

internal sealed partial class RepoRadarExtensionPage : ListPage
{
    public RepoRadarExtensionPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Repo Radar";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        return [
            new ListItem(new NoOpCommand()) { Title = "TODO: Implement your extension here" }
        ];
    }

    private async IListItem[] ReadProjects()
    {

    }
}
