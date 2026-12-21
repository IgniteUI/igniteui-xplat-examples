//begin imports
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Maps;
using System;
//end imports

public class EditorChangeImagerySource
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeImagerySource(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var name = args.NewValue.ToString();
        if (name == "OpenStreetMaps")
        {
            map.BackgroundContent = new OpenStreetMapImagery();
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
