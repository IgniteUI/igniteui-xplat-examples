//begin template
//begin imports
using Infragistics.Controls.Charts;
using System;
//end imports

public class MapTemperatureTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler MapTemperatureTooltipTemplate = (sender, args) =>
    {
        var content = args.CurrentView as Gtk.Box;
        if (content == null)
        {
            content = CreateMapTemperatureTooltipTemplateContent();
            args.CurrentView = content;
        }
        // The isotherm point under the pointer: the temperature it carries and where it is.
        var item = (WorldLocation)args.CurrentData.Item;
        var rows = content.Children;
        SetTooltipValue(rows[0], item.Value.ToString("0.0") + "°C");
        SetTooltipValue(rows[1], FormatLatitude(item.Lat));
        SetTooltipValue(rows[2], FormatLongitude(item.Lon));
    };
    //end content

    //begin supportingMethods
    private static Gtk.Box CreateMapTemperatureTooltipTemplateContent()
    {
        var content = new Gtk.Box(Gtk.Orientation.Vertical, 0);
        content.Margin = 5;
        foreach (var label in new[] { "Temperature", "Latitude", "Longitude" })
        {
            var row = new Gtk.Box(Gtk.Orientation.Horizontal, 0);
            var name = new Gtk.Label(label + ":");
            name.Xalign = 0;
            name.WidthRequest = 90;
            row.PackStart(name, false, false, 0);
            var value = new Gtk.Label();
            value.Xalign = 0;
            row.PackStart(value, false, false, 0);
            content.PackStart(row, false, false, 0);
        }
        content.ShowAll();
        return content;
    }

    private static void SetTooltipValue(Gtk.Widget row, string text)
    {
        ((Gtk.Label)((Gtk.Box)row).Children[1]).Text = text;
    }

    private static string FormatLatitude(double latitude)
    {
        return Math.Abs(latitude).ToString("0.0") + "°" + (latitude > 0 ? "N" : "S");
    }

    private static string FormatLongitude(double longitude)
    {
        var magnitude = Math.Abs(longitude);
        return magnitude.ToString(magnitude < 100 ? "0.0" : "0") + (longitude > 0 ? "°E" : "°W");
    }
    //end supportingMethods
}
//end template
