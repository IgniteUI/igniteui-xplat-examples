//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class MapOfflineImagerySourceChanged
{
    //begin eventHandler
    public void MapOfflineImagerySourceChanged(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var source = args.NewValue.ToString();
        var isAzure = source.StartsWith("AzureMaps ", StringComparison.Ordinal);
        IgbGeographicMapImagery imagery = source == "OpenStreetMaps"
            ? (IgbGeographicMapImagery)new IgbOpenStreetMapImagery()
            : isAzure ? new IgbAzureMapsImagery() : new IgbArcGISOnlineMapImagery();
        imagery.IsDryRun = true;
        imagery.DryRunRequestScript = "MapOfflineImageryResponse";
        if (imagery is IgbArcGISOnlineMapImagery arcgis) arcgis.MapServerUri = source;
        if (imagery is IgbAzureMapsImagery azure)
        {
            var style = source.Substring("AzureMaps ".Length);
            var keyEditor = CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("AzureMapsKeyEditor");
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
            azure.ImageryStyle = (AzureMapsImageryStyle)Enum.Parse(typeof(AzureMapsImageryStyle), style);
        }
        map.BackgroundContent = imagery;
        if (isAzure)
        {
            if (source.StartsWith("AzureMaps Traffic", StringComparison.Ordinal))
            {
                map.ZoomToGeographic(new Rect() { Left = -74.2591, Top = 40.4774, Width = 0.5587, Height = 0.4402 });
            }
            else
            {
                map.ZoomToGeographic(new Rect() { Left = -134.5, Top = 16.0, Width = 70.0, Height = 37.0 });
            }
        }
    }
    //end eventHandler
}
