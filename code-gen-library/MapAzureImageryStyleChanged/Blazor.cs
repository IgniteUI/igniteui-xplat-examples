//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class MapAzureImageryStyleChanged
{
    //begin eventHandler
    public void MapAzureImageryStyleChanged(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // The row sets the overlay's style itself; what goes under it and where to look depend on
        // the style. Traffic and weather read best over dark grey, everything else over satellite.
        // Traffic is street-level, so it opens on New York City; the rest open on the United States.
        var style = args.NewValue.ToString();
        var isTraffic = style.StartsWith("Traffic", StringComparison.Ordinal);
        var isWeather = style.StartsWith("Weather", StringComparison.Ordinal);
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");

        var background = (IgbAzureMapsImagery)map.BackgroundContent;
        background.ImageryStyle = isTraffic || isWeather ? AzureMapsImageryStyle.DarkGrey : AzureMapsImageryStyle.Satellite;

        if (isTraffic)
        {
            map.ZoomToGeographic(new Rect() { Left = -74.2591, Top = 40.4774, Width = 0.5587, Height = 0.4402 });
        }
        else
        {
            map.ZoomToGeographic(new Rect() { Left = -134.5, Top = 16.0, Width = 70.0, Height = 37.0 });
        }
    }
    //end eventHandler
}
