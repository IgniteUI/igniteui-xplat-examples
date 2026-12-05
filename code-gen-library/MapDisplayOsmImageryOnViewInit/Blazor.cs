//begin imports
using IgniteUI.Blazor.Controls;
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
    public void MapDisplayOsmImageryOnViewInit()
    {
        var region = new Rect() { Left = -150.0, Top = -60.0, Width = 315.0, Height = 140.0 };
        CodeGenHelper.GetDescription<IgbGeographicMap>("content").ZoomToGeographic(region);
    }
    //end eventHandler
}
