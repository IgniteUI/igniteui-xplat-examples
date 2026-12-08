//begin imports
using IgniteUI.Blazor.Controls;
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
    public void MapSynchronizationOnViewInit()
    {
        var region = new Rect() { Left = -36.0, Top = 31.0, Width = 98.0, Height = 38.0 };
        CodeGenHelper.GetDescription<IgbGeographicMap>("content").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<IgbGeographicMap>("contentBottom").ZoomToGeographic(region);
    }
    //end eventHandler
}
