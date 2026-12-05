//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class MapZoomWindowRoadsOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on the roads of central and eastern North America rather than on the whole world: the
    /// window is the part of the world shown, as fractions of its width and height. It is the view's initial state,
    /// so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
    /// </summary>
    public void MapZoomWindowRoadsOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        map.WindowRect = new Rect() { Left = 0.195, Top = 0.325, Width = 0.2, Height = 0.1 };
    }
    //end eventHandler
}
