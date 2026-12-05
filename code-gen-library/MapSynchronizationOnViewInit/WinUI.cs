//begin imports
using Infragistics.Controls.Maps;
using System;
//end imports

public class MapSynchronizationOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// Both maps open on Europe. They follow each other's window once the user moves either; their initial
    /// window is the views' state, so it is set once when they are ready, and a re-render cannot put it back
    /// over the user's zoom.
    /// </summary>
    //WinUI: System.Action
    public void MapSynchronizationOnViewInit()
    {
        var region = new Infragistics.Controls.IGRect(-36.0, 31.0, 98.0, 38.0);
        CodeGenHelper.GetDescription<XamGeographicMap>("content").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<XamGeographicMap>("contentBottom").ZoomToGeographic(region);
    }
    //end eventHandler
}
