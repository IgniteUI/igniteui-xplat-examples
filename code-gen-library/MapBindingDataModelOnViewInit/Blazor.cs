//begin imports
using IgniteUI.Blazor.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
//end imports

public class MapBindingDataModelOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void MapBindingDataModelOnViewInit()
    {
        var geoMap = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        geoMap.WindowRect = new Rect() { Left = 0.2, Top = 0.1, Width = 0.6, Height = 0.6 };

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
    public void AddFlightRoute(IgbGeographicMap geoMap, FlightInfo flight, int index)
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

        var lineSeries = new IgbGeographicPolylineSeries();
        lineSeries.Name = "flight" + index + "Route";
        lineSeries.DataSource = geoRoutes;
        lineSeries.ShapeMemberPath = "Points";
        lineSeries.ShapeStrokeThickness = 9;
        lineSeries.ShapeOpacity = 0.5;
        lineSeries.ShapeStroke = flight.Color;
        // the route's two cities, how far apart they are and how long the flight takes
        lineSeries.TooltipTemplate = (context) => (builder) =>
        {
            dynamic route = context.Item;
            if (route == null)
            {
                return;
            }
            string title = route.Origin.Name + " - " + route.Dest.Name;
            double distance = Convert.ToDouble(route.Distance);
            double time = Convert.ToDouble(route.Time);
            builder.OpenElement(0, "div");
            builder.OpenRegion(1);
            AddTooltipTitle(builder, title, null);
            builder.CloseRegion();
            builder.OpenElement(2, "div");
            builder.AddAttribute(3, "class", "tooltipBox");
            builder.OpenRegion(4);
            AddTooltipRow(builder, "Distance:", distance.ToString("F0", CultureInfo.InvariantCulture) + " km");
            builder.CloseRegion();
            builder.OpenRegion(5);
            AddTooltipRow(builder, "Duration:", time.ToString("F1", CultureInfo.InvariantCulture) + " h");
            builder.CloseRegion();
            builder.CloseElement();
            builder.CloseElement();
        };
        geoMap.Series.Add(lineSeries);
    }

    /// <summary>The cities at either end, in the flight's own colour.</summary>
    public void AddFlightCities(IgbGeographicMap geoMap, FlightInfo flight, int index)
    {
        var geoLocations = new List<WorldCity>() { flight.Origin, flight.Dest };

        var symbolSeries = new IgbGeographicSymbolSeries();
        symbolSeries.Name = "flight" + index + "Cities";
        symbolSeries.DataSource = geoLocations;
        symbolSeries.MarkerType = MarkerType.Circle;
        symbolSeries.LatitudeMemberPath = "Lat";
        symbolSeries.LongitudeMemberPath = "Lon";
        symbolSeries.MarkerBrush = "White";
        symbolSeries.MarkerOutline = flight.Color;
        symbolSeries.Thickness = 1;
        // the city under a title in its flight's colour, with its country and where it is
        symbolSeries.TooltipTemplate = (context) => (builder) =>
        {
            dynamic city = context.Item;
            if (city == null)
            {
                return;
            }
            string name = city.Name;
            string country = city.Country;
            double lat = Convert.ToDouble(city.Lat);
            double lon = Convert.ToDouble(city.Lon);
            builder.OpenElement(0, "div");
            builder.OpenRegion(1);
            AddTooltipTitle(builder, name, flight.Color);
            builder.CloseRegion();
            builder.OpenElement(2, "div");
            builder.AddAttribute(3, "class", "tooltipBox");
            builder.OpenRegion(4);
            AddTooltipRow(builder, "Country:", country);
            builder.CloseRegion();
            builder.OpenRegion(5);
            AddTooltipRow(builder, "Latitude:", WorldUtils.ToStringLat(lat));
            builder.CloseRegion();
            builder.OpenRegion(6);
            AddTooltipRow(builder, "Longitude:", WorldUtils.ToStringLon(lon));
            builder.CloseRegion();
            builder.CloseElement();
            builder.CloseElement();
        };
        geoMap.Series.Add(symbolSeries);
    }

    /// <summary>A tooltip's title, in the given colour when there is one.</summary>
    public static void AddTooltipTitle(RenderTreeBuilder builder, string title, string color)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", "tooltipTitle");
        if (color != null)
        {
            builder.AddAttribute(2, "style", "color: " + color);
        }
        builder.AddContent(3, title);
        builder.CloseElement();
    }

    /// <summary>A row of a tooltip: what the value is, and the value.</summary>
    public static void AddTooltipRow(RenderTreeBuilder builder, string label, string value)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", "tooltipRow");
        builder.OpenElement(2, "div");
        builder.AddAttribute(3, "class", "tooltipLbl");
        builder.AddContent(4, label);
        builder.CloseElement();
        builder.OpenElement(5, "div");
        builder.AddAttribute(6, "class", "tooltipVal");
        builder.AddContent(7, value);
        builder.CloseElement();
        builder.CloseElement();
    }
    //end eventHandler
}
