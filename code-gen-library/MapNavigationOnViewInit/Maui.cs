//begin imports
using Infragistics.Maui.Controls.Maps;
using System;
//end imports

public class MapNavigationOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void MapNavigationOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var region = new Infragistics.Maui.Rect(-134.5, 16.0, 70.0, 37.0);
        map.ZoomToGeographic(region);
    }
    //end eventHandler
}
