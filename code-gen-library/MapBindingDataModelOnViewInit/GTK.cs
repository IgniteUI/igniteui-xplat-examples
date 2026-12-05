//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using System;
using System.Collections.Generic;
using System.Linq;
using Infragistics.Core.Graphics;
using System.Globalization;
//end imports

public class MapBindingDataModelOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void MapBindingDataModelOnViewInit()
    {
        var geoMap = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        geoMap.UpdateZoomWindow(new Infragistics.Core.Rect(0.2, 0.1, 0.6, 0.6));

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
    public void AddFlightRoute(XamGeographicMap geoMap, FlightInfo flight, int index)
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
        lineSeries.ShapeStrokeThickness = 9;
        lineSeries.ShapeOpacity = 0.5;
        lineSeries.ShapeStroke = BrushFromName(flight.Color);
        // the route's two cities, how far apart they are and how long the flight takes; the series asks
        // for the tooltip's content each time it shows it, handing back the content it was given last time
        lineSeries.ChartToolTipUpdating += (sender, args) =>
        {
            var content = args.CurrentView as Gtk.Box;
            if (content == null)
            {
                content = CreateTooltipContent(null, "Distance:", "Duration:");
                args.CurrentView = content;
            }
            var route = args.CurrentData.Item as FlightInfo;
            if (route == null)
            {
                return;
            }
            SetTooltipText(content, route.Origin.Name + " - " + route.Dest.Name,
                route.Distance.ToString("F0", CultureInfo.InvariantCulture) + " km",
                route.Time.ToString("F1", CultureInfo.InvariantCulture) + " h");
        };
        geoMap.Series.Add(lineSeries);
    }

    /// <summary>The cities at either end, in the flight's own colour.</summary>
    public void AddFlightCities(XamGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoLocations = new List<WorldCity>() { flight.Origin, flight.Dest };

        var symbolSeries = new GeographicSymbolSeries();
        symbolSeries.Name = "flight" + index + "Cities";
        symbolSeries.DataSource = geoLocations;
        symbolSeries.MarkerType = Infragistics.Controls.Charts.MarkerType.Circle;
        symbolSeries.LatitudeMemberPath = "Lat";
        symbolSeries.LongitudeMemberPath = "Lon";
        symbolSeries.MarkerBrush = BrushFromName("White");
        symbolSeries.MarkerOutline = BrushFromName(flight.Color);
        symbolSeries.Thickness = 1;
        // the city under a title in its flight's colour, with its country and where it is
        symbolSeries.ChartToolTipUpdating += (sender, args) =>
        {
            var content = args.CurrentView as Gtk.Box;
            if (content == null)
            {
                content = CreateTooltipContent(BrushFromName(flight.Color), "Country:", "Latitude:", "Longitude:");
                args.CurrentView = content;
            }
            var city = args.CurrentData.Item as WorldCity;
            if (city == null)
            {
                return;
            }
            SetTooltipText(content, city.Name, city.Country,
                WorldUtils.ToStringLat(city.Lat), WorldUtils.ToStringLon(city.Lon));
        };
        geoMap.Series.Add(symbolSeries);
    }

    /// <summary>
    /// A tooltip's content: a bold title, in the given brush when there is one, over a row for each label
    /// with the label's value beside it.
    /// </summary>
    public static Gtk.Box CreateTooltipContent(SolidColorBrush titleBrush, params string[] labels)
    {
        var content = new Gtk.Box(Gtk.Orientation.Vertical, 0);
        content.Margin = 5;
        var title = new Gtk.Label();
        title.Xalign = 0;
        title.MarginBottom = 4;
        var bold = new Pango.AttrList();
        bold.Insert(new Pango.AttrWeight(Pango.Weight.Bold));
        title.Attributes = bold;
        if (titleBrush != null)
        {
            var color = titleBrush.Color;
            title.OverrideColor(Gtk.StateFlags.Normal, new Gdk.RGBA()
            {
                Red = color.R / 255.0, Green = color.G / 255.0, Blue = color.B / 255.0, Alpha = color.A / 255.0
            });
        }
        content.PackStart(title, false, false, 0);
        foreach (var label in labels)
        {
            var row = new Gtk.Box(Gtk.Orientation.Horizontal, 0);
            var name = new Gtk.Label(label);
            name.Xalign = 0;
            name.WidthRequest = 70;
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
    /// <summary>GTK has no BrushConverter; flight colours are named by the static Colors fields.</summary>
    public static SolidColorBrush BrushFromName(string name)
    {
        var color = typeof(Colors).GetField(name)?.GetValue(null);
        return new SolidColorBrush(color is Color c ? c : Colors.Gray);
    }
    //end eventHandler
}
