//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class EditorChangeImagerySource
{
    //begin eventHandler
    public void EditorChangeImagerySource(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var name = args.NewValue.ToString();
        if (name == "OpenStreetMaps")
        {
            map.BackgroundContent = new IgbOpenStreetMapImagery();
        }
        else if (name.StartsWith("AzureMaps ", StringComparison.Ordinal))
        {
            // Azure serves nothing without a key: the one typed into the key row, if any, goes with the
            // style. Traffic is street-level, so it opens on New York City; the rest on the United States.
            var style = name.Substring("AzureMaps ".Length);
            var keyEditor = CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("AzureMapsKeyEditor");
            var azure = new IgbAzureMapsImagery();
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
            azure.ImageryStyle = (AzureMapsImageryStyle)Enum.Parse(typeof(AzureMapsImageryStyle), style);
            map.BackgroundContent = azure;
            if (style.StartsWith("Traffic", StringComparison.Ordinal))
            {
                map.ZoomToGeographic(new Rect() { Left = -74.2591, Top = 40.4774, Width = 0.5587, Height = 0.4402 });
            }
            else
            {
                map.ZoomToGeographic(new Rect() { Left = -134.5, Top = 16.0, Width = 70.0, Height = 37.0 });
            }
        }
        else
        {
            var imagery = new IgbArcGISOnlineMapImagery();
            imagery.MapServerUri = name;
            map.BackgroundContent = imagery;
        }
    }
    //end eventHandler
}
