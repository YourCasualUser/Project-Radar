using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Text.Json;

namespace ProjectRadarExtension.Pages;

internal sealed partial class DetailPage : ContentPage
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };


    public override IContent[] GetContent()
    {
        throw new System.NotImplementedException();
    }
}
