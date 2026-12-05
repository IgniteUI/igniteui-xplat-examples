//begin imports
using Infragistics.Controls.Maps;
using System;
using System.Windows;
//end imports

public class MapZoomWindowOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on the populated middle of the world rather than on all of it: the window is the
    /// part of the world shown, as fractions of its width and height. It is the view's initial state,
    /// so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
    /// </summary>
    //WPF: System.Action
    public void MapZoomWindowOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        map.UpdateZoomWindow(new Rect(0.2, 0.1, 0.6, 0.6));
    }
    //end eventHandler
}
