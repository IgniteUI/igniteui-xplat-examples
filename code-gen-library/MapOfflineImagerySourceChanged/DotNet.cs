//begin imports
using System;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
//end imports

public class MapOfflineImagerySourceChanged
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void MapOfflineImagerySourceChanged(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var response = CodeGenHelper.FindByName<ImageryRequestEventHandler>("MapOfflineImageryResponse");
        if (response == null) throw new InvalidOperationException("The sidecar's offline imagery response handler is not bound.");
        var source = args.NewValue.ToString();
        var isAzure = source.StartsWith("AzureMaps ", StringComparison.Ordinal);
        GeographicMapImagery imagery = source == "OpenStreetMaps"
            ? (GeographicMapImagery)new OpenStreetMapImagery()
            : isAzure ? new AzureMapsImagery() : new ArcGISOnlineMapImagery();
        imagery.IsDryRun = true;
        imagery.DryRunRequest += response;
        if (imagery is ArcGISOnlineMapImagery arcgis) arcgis.MapServerUri = source;
        if (imagery is AzureMapsImagery azure)
        {
            var style = source.Substring("AzureMaps ".Length);
            var keyEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("AzureMapsKeyEditor");
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
            azure.ImageryStyle = (AzureMapsImageryStyle)Enum.Parse(typeof(AzureMapsImageryStyle), style);
        }
        map.BackgroundContent = imagery;
        if (isAzure)
        {
            // The region is the map's own rectangle type, which differs by platform, so it is taken
            // from the map and moved rather than named.
            var region = map.ActualWindowRect;
            if (source.StartsWith("AzureMaps Traffic", StringComparison.Ordinal))
            {
                region.X = -74.2591; region.Y = 40.4774; region.Width = 0.5587; region.Height = 0.4402;
            }
            else
            {
                region.X = -134.5; region.Y = 16.0; region.Width = 70.0; region.Height = 37.0;
            }
            map.ZoomToGeographic(region);
        }
    }
    //end eventHandler
}
