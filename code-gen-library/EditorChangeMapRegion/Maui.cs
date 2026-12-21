//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Maps;
using System;
using System.Collections.Generic;
//end imports

public class EditorChangeMapRegion
{
    //begin eventHandler
    public Dictionary<string, Infragistics.Maui.Rect> MapRegions = new Dictionary<string, Infragistics.Maui.Rect>
    {
        { "Australia", new Infragistics.Maui.Rect(81.5, -52.0, 98.0, 56.0) },
        { "Caribbean", new Infragistics.Maui.Rect(-92.9, 5.4, 35.1, 25.8) },
        { "Egypt", new Infragistics.Maui.Rect(19.3, 19.9, 19.3, 13.4) },
        { "European", new Infragistics.Maui.Rect(-36.0, 31.0, 98.0, 38.0) },
        { "Hawaii", new Infragistics.Maui.Rect(-161.2, 18.5, 6.6, 4.8) },
        { "Japan", new Infragistics.Maui.Rect(122.7, 29.4, 27.5, 17.0) },
        { "Poland", new Infragistics.Maui.Rect(13.0, 48.0, 11.0, 9.0) },
        { "SouthAfrica", new Infragistics.Maui.Rect(9.0, -37.1, 26.0, 17.8) },
        { "UnitedKingdom", new Infragistics.Maui.Rect(-15.0, 49.5, 22.5, 8.0) },
        { "UnitedStates", new Infragistics.Maui.Rect(-134.5, 16.0, 70.0, 37.0) },
        { "Uruguay", new Infragistics.Maui.Rect(-62.1, -35.7, 10.6, 7.0) }
    };

    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeMapRegion(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var name = args.NewValue.ToString();
        if (this.MapRegions.TryGetValue(name, out var region))
        {
            map.ZoomToGeographic(region);
        }
    }
    //end eventHandler
}
