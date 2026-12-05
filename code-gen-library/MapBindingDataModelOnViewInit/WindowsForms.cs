//begin imports
using System.Collections.Generic;
using System.Drawing;
using Infragistics.Win.DataVisualization;
using System.Globalization;
//end imports

public class MapBindingDataModelOnViewInit
{
    //begin eventHandler
    //WindowsForms: System.Action
    public void MapBindingDataModelOnViewInit()
    {
        var geoMap = CodeGenHelper.GetDescription<UltraGeographicMap>("content");
        geoMap.UpdateZoomWindow(new Rectangle(0.2, 0.1, 0.6, 0.6));

        var CityDAL = new WorldCity() { Lat = 32.763, Lon = -96.663, Country = "US", Name = "Dallas" };
        var CitySYD = new WorldCity() { Lat = -33.889, Lon = 151.028, Country = "Australia", Name = "Sydney" };
        var CityNZL = new WorldCity() { Lat = -36.848, Lon = 174.763, Country = "New Zealand", Name = "Auckland" };
        var CityQTR = new WorldCity() { Lat = 25.285, Lon = 51.531, Country = "Qatar", Name = "Doha" };
        var CityPAN = new WorldCity() { Lat = 8.949, Lon = -79.4, Country = "Panama", Name = "Panama" };
        var CityCHL = new WorldCity() { Lat = -33.475, Lon = -70.647, Country = "Chile", Name = "Santiago" };
        var CityJAP = new WorldCity() { Lat = 35.683, Lon = 139.809, Country = "Japan", Name = "Tokyo" };
        var CityALT = new WorldCity() { Lat = 33.795, Lon = -84.349, Country = "US", Name = "Atlanta" };
        var CityJOH = new WorldCity() { Lat = -26.178, Lon = 28.004, Country = "South Africa", Name = "Johannesburg" };
        var CityNYC = new WorldCity() { Lat = 40.75, Lon = -74.0999, Country = "US", Name = "New York" };
        var CitySNG = new WorldCity() { Lat = 1.229, Lon = 104.177, Country = "Singapore", Name = "Singapore" };
        var CityMOS = new WorldCity() { Lat = 55.75, Lon = 37.7, Country = "Russia", Name = "Moscow" };
        var CityROM = new WorldCity() { Lat = 41.88, Lon = 12.52, Country = "Italy", Name = "Roma" };
        var CityLAX = new WorldCity() { Lat = 34.0, Lon = -118.25, Country = "US", Name = "Los Angeles" };

        var flights = new List<FlightInfo>() {
            new FlightInfo() { Origin = CityDAL, Dest = CitySNG, Color = "Green" },
            new FlightInfo() { Origin = CityMOS, Dest = CityNZL, Color = "Red" },
            new FlightInfo() { Origin = CityCHL, Dest = CityJAP, Color = "Blue" },
            new FlightInfo() { Origin = CityPAN, Dest = CityROM, Color = "Orange" },
            new FlightInfo() { Origin = CityALT, Dest = CityJOH, Color = "Black" },
            new FlightInfo() { Origin = CityNYC, Dest = CityQTR, Color = "Purple" },
            new FlightInfo() { Origin = CityLAX, Dest = CitySYD, Color = "Gray" }
        };

        // the route first, so that the cities at either end of it draw on top
        for (var i = 0; i < flights.Count; i++)
        {
            AddFlightRoute(geoMap, flights[i], i);
            AddFlightCities(geoMap, flights[i], i);
        }
    }

    /// <summary>The flight itself, as a great circle path between its two cities.</summary>
    public void AddFlightRoute(UltraGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoOrigin = new GeoLocation() { Lat = flight.Origin.Lat, Lon = flight.Origin.Lon };
        var geoDest = new GeoLocation() { Lat = flight.Dest.Lat, Lon = flight.Dest.Lon };
        var geoDistance = WorldUtils.CalcDistance(geoOrigin, geoDest);
        var geoRoutes = new List<FlightInfo>() {
            new FlightInfo() {
                Points = WorldUtils.CalcPaths(geoOrigin, geoDest),
                Origin = flight.Origin,
                Dest = flight.Dest,
                Distance = geoDistance,
                Time = geoDistance / 850
            }
        };

        var lineSeries = new GeographicPolylineSeries();
        lineSeries.Name = "flight" + index + "Route";
        lineSeries.DataSource = geoRoutes;
        lineSeries.ShapeMemberPath = "Points";
        lineSeries.Thickness = 9;
        lineSeries.Opacity = 0.5;
        lineSeries.Outline = new SolidColorBrush(ColorTranslator.FromHtml(flight.Color));
        // the route's two cities, how far apart they are and how long the flight takes; the series asks
        // for the tooltip's content each time it shows it, handing back the content it returned last time
        lineSeries.TooltipContentUpdating += (sender, e) =>
        {
            var route = e.DataContext.Item as FlightInfo;
            var content = e.CurrentContent as System.Windows.Forms.TableLayoutPanel;
            if (route == null || (content != null && content.Tag == route))
            {
                return content;
            }
            content = CreateTooltipContent(Color.Empty, route.Origin.Name + " - " + route.Dest.Name,
                "Distance:", route.Distance.ToString("F0", CultureInfo.InvariantCulture) + " km",
                "Duration:", route.Time.ToString("F1", CultureInfo.InvariantCulture) + " h");
            content.Tag = route;
            return content;
        };
        geoMap.Series.Add(lineSeries);
    }

    /// <summary>The cities at either end, in the flight's own colour.</summary>
    public void AddFlightCities(UltraGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoLocations = new List<WorldCity>() { flight.Origin, flight.Dest };

        var symbolSeries = new GeographicSymbolSeries();
        symbolSeries.Name = "flight" + index + "Cities";
        symbolSeries.DataSource = geoLocations;
        symbolSeries.MarkerType = MarkerType.Circle;
        symbolSeries.LatitudeMemberPath = "Lat";
        symbolSeries.LongitudeMemberPath = "Lon";
        symbolSeries.MarkerBrush = new SolidColorBrush(Color.White);
        symbolSeries.MarkerOutline = new SolidColorBrush(ColorTranslator.FromHtml(flight.Color));
        symbolSeries.Thickness = 1;
        // the city under a title in its flight's colour, with its country and where it is
        symbolSeries.TooltipContentUpdating += (sender, e) =>
        {
            var city = e.DataContext.Item as WorldCity;
            var content = e.CurrentContent as System.Windows.Forms.TableLayoutPanel;
            if (city == null || (content != null && content.Tag == city))
            {
                return content;
            }
            content = CreateTooltipContent(ColorTranslator.FromHtml(flight.Color), city.Name,
                "Country:", city.Country,
                "Latitude:", WorldUtils.ToStringLat(city.Lat),
                "Longitude:", WorldUtils.ToStringLon(city.Lon));
            content.Tag = city;
            return content;
        };
        geoMap.Series.Add(symbolSeries);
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
