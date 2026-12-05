//begin template
//begin imports
using Infragistics.Controls.Charts;
using System;
//end imports

public class MapContourTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler MapContourTooltipTemplate = (sender, args) =>
    {
        var content = args.CurrentView as Gtk.Box;
        if (content == null)
        {
            content = CreateMapContourTooltipTemplateContent();
            args.CurrentView = content;
        }
        // A contour line has no data item of its own: what the series hands the tooltip is the value the
        // hovered line is drawn at, which here is a temperature.
        var value = Convert.ToDouble(args.CurrentData.Item);
        var rows = content.Children;
        SetTooltipValue(rows[0], value.ToString("0.0") + "°C");
    };
    //end content

    //begin supportingMethods
    private static Gtk.Box CreateMapContourTooltipTemplateContent()
    {
        var content = new Gtk.Box(Gtk.Orientation.Vertical, 0);
        content.Margin = 5;
        foreach (var label in new[] { "Temperature" })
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
    //end supportingMethods
}
//end template
