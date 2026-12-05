//begin template
//begin imports
using Infragistics.Controls.Charts;
using System;
//end imports

public class MapCityTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler MapCityTooltipTemplate = (sender, args) =>
    {
        var content = args.CurrentView as Gtk.Box;
        if (content == null)
        {
            content = CreateMapCityTooltipTemplateContent();
            args.CurrentView = content;
        }
        // The city under the pointer, with the population its bubble is sized and coloured by (in millions)
        // and where it is.
        var item = (WorldCitiesItem)args.CurrentData.Item;
        var rows = content.Children;
        ((Gtk.Label)rows[0]).Text = item.Name;
        SetTooltipValue(rows[1], item.Country);
        SetTooltipValue(rows[2], item.Population.ToString("0.0") + " M");
        SetTooltipValue(rows[3], FormatLatitude(item.Y));
        SetTooltipValue(rows[4], FormatLongitude(item.X));
    };
    //end content

    //begin supportingMethods
    private static Gtk.Box CreateMapCityTooltipTemplateContent()
    {
        var content = new Gtk.Box(Gtk.Orientation.Vertical, 0);
        content.Margin = 5;
        var title = new Gtk.Label();
        title.Xalign = 0;
        title.MarginBottom = 4;
        var bold = new Pango.AttrList();
        bold.Insert(new Pango.AttrWeight(Pango.Weight.Bold));
        title.Attributes = bold;
        content.PackStart(title, false, false, 0);
        foreach (var label in new[] { "Country", "Population", "Latitude", "Longitude" })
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
