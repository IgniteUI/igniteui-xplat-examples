//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
using System;
//end imports

public class EditorChangeImagerySource
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeImagerySource(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var name = args.NewValue.ToString();
        if (name == "OpenStreetMaps")
        {
            map.BackgroundContent = new OpenStreetMapImagery();
        }
        else if (name.StartsWith("AzureMaps ", StringComparison.Ordinal))
        {
            // Azure serves nothing without a key: the one typed into the key row, if any, goes with the
            // style. Traffic is street-level, so it opens on New York City; the rest on the United States.
            var style = name.Substring("AzureMaps ".Length);
            var keyEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("AzureMapsKeyEditor");
            var azure = new AzureMapsImagery();
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
            azure.ImageryStyle = (AzureMapsImageryStyle)Enum.Parse(typeof(AzureMapsImageryStyle), style);
            map.BackgroundContent = azure;
            // The region is the map's own rectangle type, which differs by platform, so it is taken
            // from the map and moved rather than named.
            var region = map.ActualWindowRect;
            if (style.StartsWith("Traffic", StringComparison.Ordinal))
            {
                region.X = -74.2591; region.Y = 40.4774; region.Width = 0.5587; region.Height = 0.4402;
            }
            else
            {
                region.X = -134.5; region.Y = 16.0; region.Width = 70.0; region.Height = 37.0;
            }
            map.ZoomToGeographic(region);
        }
        else
        {
            var imagery = new ArcGISOnlineMapImagery();
            imagery.MapServerUri = name;
            map.BackgroundContent = imagery;
        }
    }
    //end eventHandler
}
