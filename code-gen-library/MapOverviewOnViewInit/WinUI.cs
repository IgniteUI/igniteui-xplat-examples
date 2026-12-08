//begin imports
using Infragistics.Controls.Maps;
using System;
//end imports

public class MapOverviewOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on most of the inhabited world rather than on all of it, as fractions of the world's
    /// width and height. It is the view's initial state, so it is set once when the view is ready, and a
    /// re-render cannot put it back over the user's zoom.
    /// </summary>
    //WinUI: System.Action
    public void MapOverviewOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        map.UpdateZoomWindow(new Infragistics.Controls.IGRect(0.2, 0.1, 0.7, 0.7));
    }
    //end eventHandler
}
