//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
using System;
using System.Globalization;
//end imports

public class MapNavigationWindowRectChanged
{
    //begin eventHandler
    /// <summary>
    /// Each time the map's window moves, the panel reports where it now is: the geographic region it
    /// shows, the window itself as fractions of the world, and the window's position and scale. The
    /// window rect is the event's new value; the position is its top-left corner and the map's scale is
    /// the smaller of its width and height, which is what the map's actual window properties hold.
    /// </summary>
    //WinUI: Infragistics.Controls.RectChangedEventHandler
    public void MapNavigationWindowRectChanged(object sender, RectChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var windowRect = args.NewRect;
        var geoRect = map.GetGeographicFromZoom(windowRect);

        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("geographicRect").PrimitiveValue =
            "T: " + this.MapNavigationToLatitude(geoRect.Top) +
            "  L: " + this.MapNavigationToLongitude(geoRect.Left) +
            "  H: " + this.MapNavigationToLongitude(geoRect.Height) +
            "  W: " + this.MapNavigationToLongitude(geoRect.Width);
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("windowRect").PrimitiveValue =
            "T: " + windowRect.Top.ToString("F4", CultureInfo.InvariantCulture) +
            "  L: " + windowRect.Left.ToString("F4", CultureInfo.InvariantCulture) +
            "  H: " + windowRect.Height.ToString("F4", CultureInfo.InvariantCulture) +
            "  W: " + windowRect.Width.ToString("F4", CultureInfo.InvariantCulture);
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("windowPosition").PrimitiveValue =
            "Horizontal: " + windowRect.Left.ToString("F4", CultureInfo.InvariantCulture) +
            "  Vertical: " + windowRect.Top.ToString("F4", CultureInfo.InvariantCulture) +
            "  Scale: " + Math.Min(windowRect.Width, windowRect.Height).ToString("F4", CultureInfo.InvariantCulture);
    }

    public string MapNavigationToLongitude(double value)
    {
        var clamped = Math.Min(180.0, Math.Max(-180.0, value));
        return Math.Abs(clamped).ToString("F1", CultureInfo.InvariantCulture) + (clamped > 0 ? "°E" : "°W");
    }

    public string MapNavigationToLatitude(double value)
    {
        var clamped = Math.Min(90.0, Math.Max(-90.0, value));
        return Math.Abs(clamped).ToString("F1", CultureInfo.InvariantCulture) + (clamped > 0 ? "°N" : "°S");
    }
    //end eventHandler
}
