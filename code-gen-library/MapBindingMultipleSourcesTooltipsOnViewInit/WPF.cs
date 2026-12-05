//begin imports
using Infragistics.Controls.Maps;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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

        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("lineSeries");
        var flightTooltip = CreateTooltipContent(new SolidColorBrush(Color.FromRgb(151, 7, 7)), "Distance:", "Duration:", "Passengers:");
        // the series hands its tooltip the hovered item as the Item of the tooltip's data context
        flightTooltip.DataContextChanged += (sender, args) =>
        {
            var flight = (args.NewValue as Infragistics.Controls.Charts.DataContext)?.Item as global::FlightInfo;
            if (flight == null)
            {
                return;
            }
            SetTooltipText(flightTooltip, flight.Origin.Name + " - " + flight.Dest.Name,
                flight.Distance.ToString("F0", CultureInfo.InvariantCulture) + " km",
                flight.Time.ToString("F1", CultureInfo.InvariantCulture) + " h",
                flight.Passengers.ToString("F0", CultureInfo.InvariantCulture));
        };
        lineSeries.ToolTip = flightTooltip;

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("gridSeries");
        var gridlineTooltip = CreateTooltipContent(null);
        gridlineTooltip.DataContextChanged += (sender, args) =>
        {
            var gridline = (args.NewValue as Infragistics.Controls.Charts.DataContext)?.Item as global::CoordinateLine;
            if (gridline == null)
            {
                return;
            }
            SetTooltipText(gridlineTooltip,
                Math.Abs(gridline.Degree).ToString("F1", CultureInfo.InvariantCulture) + "°" + gridline.Direction);
        };
        gridSeries.ToolTip = gridlineTooltip;

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.FindByName<GeographicSymbolSeries>("symbolSeries");
        var airportTooltip = CreateTooltipContent(null, "Country:", "Population:", "Flights:");
        airportTooltip.DataContextChanged += (sender, args) =>
        {
            var airport = (args.NewValue as Infragistics.Controls.Charts.DataContext)?.Item as global::WorldCity;
            if (airport == null)
            {
                return;
            }
            SetTooltipText(airportTooltip, "City: " + airport.Name, airport.Country,
                airport.Pop.ToString("F1", CultureInfo.InvariantCulture) + " M",
                airport.Flights.ToString(CultureInfo.InvariantCulture));
        };
        symbolSeries.ToolTip = airportTooltip;
    }

    /// <summary>
    /// A tooltip's content: a bold title, in the given brush when there is one, over a row for each label
    /// with the label's value beside it.
    /// </summary>
    public static StackPanel CreateTooltipContent(Brush titleBrush, params string[] labels)
    {
        var content = new StackPanel() { Margin = new Thickness(5) };
        var title = new TextBlock() { FontWeight = FontWeights.Bold };
        if (titleBrush != null)
        {
            title.Foreground = titleBrush;
        }
        if (labels.Length > 0)
        {
            title.Margin = new Thickness(0, 0, 0, 4);
        }
        content.Children.Add(title);
        foreach (var label in labels)
        {
            var row = new StackPanel() { Orientation = System.Windows.Controls.Orientation.Horizontal };
            row.Children.Add(new TextBlock() { Text = label, Width = 80 });
            row.Children.Add(new TextBlock());
            content.Children.Add(row);
        }
        return content;
    }

    /// <summary>Fills in a tooltip's title and, in order, the values of its rows.</summary>
    public static void SetTooltipText(StackPanel content, string title, params string[] values)
    {
        ((TextBlock)content.Children[0]).Text = title;
        for (var i = 0; i < values.Length; i++)
        {
            var row = (StackPanel)content.Children[i + 1];
            ((TextBlock)row.Children[1]).Text = values[i];
        }
    }
    //end eventHandler
}
