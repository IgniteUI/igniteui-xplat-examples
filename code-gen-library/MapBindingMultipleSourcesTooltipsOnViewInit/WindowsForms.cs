//begin imports
using System;
using System.Drawing;
using System.Globalization;
using Infragistics.Win.DataVisualization;
//end imports

public class MapBindingMultipleSourcesTooltipsOnViewInit
{
    //begin eventHandler
    /// <summary>Each of the map's three data sources gets a tooltip that tells what its shapes stand for.</summary>
    //WindowsForms: System.Action
    public void MapBindingMultipleSourcesTooltipsOnViewInit()
    {
        // The flights, gridlines and airports are the WorldFlights, WorldGridlines and WorldAirports data,
        // whose types are written outside any namespace; global:: names them, so that a same-named type another
        // library item declares cannot be taken for them.
        // Each series asks for its tooltip's content each time it shows it, handing back the content it
        // returned last time, which is kept while the same item is hovered.

        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("lineSeries");
        lineSeries.TooltipContentUpdating += (sender, e) =>
        {
            var flight = e.DataContext.Item as global::FlightInfo;
            var content = e.CurrentContent as System.Windows.Forms.TableLayoutPanel;
            if (flight == null || (content != null && content.Tag == flight))
            {
                return content;
            }
            content = CreateTooltipContent(Color.FromArgb(151, 7, 7), flight.Origin.Name + " - " + flight.Dest.Name,
                "Distance:", flight.Distance.ToString("F0", CultureInfo.InvariantCulture) + " km",
                "Duration:", flight.Time.ToString("F1", CultureInfo.InvariantCulture) + " h",
                "Passengers:", flight.Passengers.ToString("F0", CultureInfo.InvariantCulture));
            content.Tag = flight;
            return content;
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.FindByName<GeographicPolylineSeries>("gridSeries");
        gridSeries.TooltipContentUpdating += (sender, e) =>
        {
            var gridline = e.DataContext.Item as global::CoordinateLine;
            var content = e.CurrentContent as System.Windows.Forms.TableLayoutPanel;
            if (gridline == null || (content != null && content.Tag == gridline))
            {
                return content;
            }
            content = CreateTooltipContent(Color.Empty,
                Math.Abs(gridline.Degree).ToString("F1", CultureInfo.InvariantCulture) + "°" + gridline.Direction);
            content.Tag = gridline;
            return content;
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.FindByName<GeographicSymbolSeries>("symbolSeries");
        symbolSeries.TooltipContentUpdating += (sender, e) =>
        {
            var airport = e.DataContext.Item as global::WorldCity;
            var content = e.CurrentContent as System.Windows.Forms.TableLayoutPanel;
            if (airport == null || (content != null && content.Tag == airport))
            {
                return content;
            }
            content = CreateTooltipContent(Color.Empty, "City: " + airport.Name,
                "Country:", airport.Country,
                "Population:", airport.Pop.ToString("F1", CultureInfo.InvariantCulture) + " M",
                "Flights:", airport.Flights.ToString(CultureInfo.InvariantCulture));
            content.Tag = airport;
            return content;
        };
    }

    /// <summary>
    /// A tooltip's content: a bold title, in the given colour unless it is empty, over a row for each
    /// label and value pair, with the value beside its label.
    /// </summary>
    public static System.Windows.Forms.TableLayoutPanel CreateTooltipContent(Color titleColor, string title, params string[] labelsAndValues)
    {
        var content = new System.Windows.Forms.TableLayoutPanel();
        content.ColumnCount = 2;
        content.AutoSize = true;
        content.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        content.Padding = new System.Windows.Forms.Padding(5);
        var titleLabel = new System.Windows.Forms.Label() { Text = title, AutoSize = true };
        titleLabel.Font = new System.Drawing.Font(titleLabel.Font, System.Drawing.FontStyle.Bold);
        if (!titleColor.IsEmpty)
        {
            titleLabel.ForeColor = titleColor;
        }
        content.Controls.Add(titleLabel, 0, 0);
        content.SetColumnSpan(titleLabel, 2);
        for (var i = 0; i + 1 < labelsAndValues.Length; i += 2)
        {
            var row = i / 2 + 1;
            content.Controls.Add(new System.Windows.Forms.Label() { Text = labelsAndValues[i], AutoSize = true }, 0, row);
            content.Controls.Add(new System.Windows.Forms.Label() { Text = labelsAndValues[i + 1], AutoSize = true }, 1, row);
        }
        return content;
    }
    //end eventHandler
}
