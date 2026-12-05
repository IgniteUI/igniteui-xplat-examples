//begin imports
using IgniteUI.Blazor.Controls;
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
    public void MapOverviewOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        map.WindowRect = new Rect() { Left = 0.2, Top = 0.1, Width = 0.7, Height = 0.7 };
    }
    //end eventHandler
}
