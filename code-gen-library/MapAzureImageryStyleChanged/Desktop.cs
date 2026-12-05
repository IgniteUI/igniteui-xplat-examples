//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
using System;
//end imports

public class MapAzureImageryStyleChanged
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void MapAzureImageryStyleChanged(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // The row sets the overlay's style itself; what goes under it and where to look depend on
        // the style. Traffic and weather read best over dark grey, everything else over satellite.
        // Traffic is street-level, so it opens on New York City; the rest open on the United States.
        var style = args.NewValue.ToString();
        var isTraffic = style.StartsWith("Traffic", StringComparison.Ordinal);
        var isWeather = style.StartsWith("Weather", StringComparison.Ordinal);
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");

        var background = (AzureMapsImagery)map.BackgroundContent;
        background.ImageryStyle = isTraffic || isWeather ? AzureMapsImageryStyle.DarkGrey : AzureMapsImageryStyle.Satellite;

        // The region is the map's own rectangle type, which differs by platform, so it is taken
        // from the map and moved rather than named.
        var region = map.ActualWindowRect;
        if (isTraffic)
        {
            region.X = -74.2591; region.Y = 40.4774; region.Width = 0.5587; region.Height = 0.4402;
        }
        else
        {
            region.X = -134.5; region.Y = 16.0; region.Width = 70.0; region.Height = 37.0;
        }
        map.ZoomToGeographic(region);
    }
    //end eventHandler
}
