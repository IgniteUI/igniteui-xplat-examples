//begin imports
using Infragistics.Controls.Maps;
using System;
//end imports

public class MapDisplayOsmImageryOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on the whole inhabited world, from the Pacific to Japan and from Antarctica to the
    /// Arctic, without the empty polar margins. It is the view's initial state, so it is set once when the
    /// view is ready, and a re-render cannot put it back over the user's zoom.
    /// </summary>
    //WinUI: System.Action
    public void MapDisplayOsmImageryOnViewInit()
    {
        var region = new Infragistics.Controls.IGRect(-150.0, -60.0, 315.0, 140.0);
        CodeGenHelper.GetDescription<XamGeographicMap>("content").ZoomToGeographic(region);
    }
    //end eventHandler
}
