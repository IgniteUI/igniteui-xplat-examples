//begin imports
using System.Drawing;
using Infragistics.Win.DataVisualization;
//end imports

public class MapZoomWindowRoadsOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The map opens on the roads of central and eastern North America rather than on the whole world: the
    /// window is the part of the world shown, as fractions of its width and height. It is the view's initial state,
    /// so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
    /// </summary>
    //WindowsForms: System.Action
    public void MapZoomWindowRoadsOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<UltraGeographicMap>("content");
        map.UpdateZoomWindow(new Rectangle(0.195, 0.325, 0.2, 0.1));
    }
    //end eventHandler
}
