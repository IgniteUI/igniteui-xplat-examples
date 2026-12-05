//begin imports
using Infragistics.Controls.Maps;
using System;
using System.Globalization;
//end imports

public class MapBindingMultipleSourcesTooltipsOnViewInit
{
    //begin eventHandler
    /// <summary>Each of the map's three data sources gets a tooltip that tells what its shapes stand for.</summary>
    //WPF: System.Action
    public void MapBindingMultipleSourcesTooltipsOnViewInit()
    {
        // The flights, gridlines and airports are the WorldFlights, WorldGridlines and WorldAirports data,
        // whose types are written outside any namespace; global:: names them, so that a same-named type another
        // library item declares cannot be taken for them.
        // Each series asks for its tooltip's content each time it shows it, handing back the content it was
        // given last time.

        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("lineSeries");
        lineSeries.ChartToolTipUpdating += (sender, args) =>
        {
            var content = args.CurrentView as Gtk.Box;
            if (content == null)
            {
                content = CreateTooltipContent(new Gdk.RGBA() { Red = 151 / 255.0, Green = 7 / 255.0, Blue = 7 / 255.0, Alpha = 1 },
                    "Distance:", "Duration:", "Passengers:");
                args.CurrentView = content;
            }
            var flight = args.CurrentData.Item as global::FlightInfo;
            if (flight == null)
            {
                return;
            }
            SetTooltipText(content, flight.Origin.Name + " - " + flight.Dest.Name,
                flight.Distance.ToString("F0", CultureInfo.InvariantCulture) + " km",
                flight.Time.ToString("F1", CultureInfo.InvariantCulture) + " h",
                flight.Passengers.ToString("F0", CultureInfo.InvariantCulture));
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("gridSeries");
        gridSeries.ChartToolTipUpdating += (sender, args) =>
        {
            var content = args.CurrentView as Gtk.Box;
            if (content == null)
            {
                content = CreateTooltipContent(null);
                args.CurrentView = content;
            }
            var gridline = args.CurrentData.Item as global::CoordinateLine;
            if (gridline == null)
            {
                return;
            }
            SetTooltipText(content,
                Math.Abs(gridline.Degree).ToString("F1", CultureInfo.InvariantCulture) + "°" + gridline.Direction);
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.FindByName<GeographicSymbolSeries>("symbolSeries");
        symbolSeries.ChartToolTipUpdating += (sender, args) =>
        {
            var content = args.CurrentView as Gtk.Box;
            if (content == null)
            {
                content = CreateTooltipContent(null, "Country:", "Population:", "Flights:");
                args.CurrentView = content;
            }
            var airport = args.CurrentData.Item as global::WorldCity;
            if (airport == null)
            {
                return;
            }
            SetTooltipText(content, "City: " + airport.Name, airport.Country,
                airport.Pop.ToString("F1", CultureInfo.InvariantCulture) + " M",
                airport.Flights.ToString(CultureInfo.InvariantCulture));
        };
    }

    /// <summary>
    /// A tooltip's content: a bold title, in the given colour when there is one, over a row for each label
    /// with the label's value beside it.
    /// </summary>
    public static Gtk.Box CreateTooltipContent(Gdk.RGBA? titleColor, params string[] labels)
    {
        var content = new Gtk.Box(Gtk.Orientation.Vertical, 0);
        content.Margin = 5;
        var title = new Gtk.Label();
        title.Xalign = 0;
        if (labels.Length > 0)
        {
            title.MarginBottom = 4;
        }
        var bold = new Pango.AttrList();
        bold.Insert(new Pango.AttrWeight(Pango.Weight.Bold));
        title.Attributes = bold;
        if (titleColor.HasValue)
        {
            title.OverrideColor(Gtk.StateFlags.Normal, titleColor.Value);
        }
        content.PackStart(title, false, false, 0);
        foreach (var label in labels)
        {
            var row = new Gtk.Box(Gtk.Orientation.Horizontal, 0);
            var name = new Gtk.Label(label);
            name.Xalign = 0;
            name.WidthRequest = 80;
            row.PackStart(name, false, false, 0);
            var value = new Gtk.Label();
            value.Xalign = 0;
            row.PackStart(value, false, false, 0);
            content.PackStart(row, false, false, 0);
        }
        content.ShowAll();
        return content;
    }

    /// <summary>Fills in a tooltip's title and, in order, the values of its rows.</summary>
    public static void SetTooltipText(Gtk.Box content, string title, params string[] values)
    {
        var lines = content.Children;
        ((Gtk.Label)lines[0]).Text = title;
        for (var i = 0; i < values.Length; i++)
        {
            ((Gtk.Label)((Gtk.Box)lines[i + 1]).Children[1]).Text = values[i];
        }
    }
    //end eventHandler
}
