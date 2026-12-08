//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class MapDisplayEsriImageryOnViewInit
{
    //begin eventHandler
    /// <summary>
    /// The three maps open on the same region, the Caribbean, so their imagery can be compared side by side.
    /// It is the views' initial state, so it is set once when they are ready, and a re-render cannot put it
    /// back over the user's zoom.
    /// </summary>
    public void MapDisplayEsriImageryOnViewInit()
    {
        var region = new Rect() { Left = -92.9, Top = 5.4, Width = 35.1, Height = 25.8 };
        CodeGenHelper.GetDescription<IgbGeographicMap>("leftContent").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<IgbGeographicMap>("content").ZoomToGeographic(region);
        CodeGenHelper.GetDescription<IgbGeographicMap>("rightContent").ZoomToGeographic(region);
    }
    //end eventHandler
}
