//begin imports
using Infragistics.Controls.Maps;
using System;
//end imports

public class MapDisplayEsriImageryOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The three maps open on the same region, the Caribbean, so their imagery can be compared side by side.
    /// It is the views' initial state, so it is set once when they are ready, and a re-render cannot put it
    /// back over the user's zoom.
    /// </summary>
    //WinUI: System.Action
    public void MapDisplayEsriImageryOnViewInit()
    {
        var region = new Infragistics.Controls.IGRect(-92.9, 5.4, 35.1, 25.8);
        CodeGenHelper.GetDescription<XamGeographicMap>("leftContent").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<XamGeographicMap>("content").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<XamGeographicMap>("rightContent").ZoomToGeographic(region);
    }
    //end eventHandler
}
