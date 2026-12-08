//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class MapZoomWindowOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on the populated middle of the world rather than on all of it: the window is the
    /// part of the world shown, as fractions of its width and height. It is the view's initial state,
    /// so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
    /// </summary>
    public void MapZoomWindowOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        map.WindowRect = new Rect() { Left = 0.2, Top = 0.1, Width = 0.6, Height = 0.6 };
    }
    //end eventHandler
}
