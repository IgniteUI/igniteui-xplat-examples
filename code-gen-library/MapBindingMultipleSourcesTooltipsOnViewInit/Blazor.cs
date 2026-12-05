//begin imports
using IgniteUI.Blazor.Controls;
using System;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
//end imports

public class MapBindingMultipleSourcesTooltipsOnViewInit
{
    //begin eventHandler
    /// <summary>Each of the map's three data sources gets a tooltip that tells what its shapes stand for.</summary>
    //WPF: System.Action
    public void MapBindingMultipleSourcesTooltipsOnViewInit()
    {
        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.FindByName<IgbGeographicPolylineSeries>("lineSeries");
        lineSeries.TooltipTemplate = (context) => (builder) =>
        {
            dynamic flight = context.Item;
            if (flight == null)
            {
                return;
            }
            string title = flight.Origin.Name + " - " + flight.Dest.Name;
            double distance = Convert.ToDouble(flight.Distance);
            double time = Convert.ToDouble(flight.Time);
            double passengers = Convert.ToDouble(flight.Passengers);
            builder.OpenElement(0, "div");
            builder.OpenRegion(1);
            AddTooltipTitle(builder, title, "rgb(151, 7, 7)");
            builder.CloseRegion();
            builder.OpenElement(2, "div");
            builder.AddAttribute(3, "class", "tooltipBox");
            builder.OpenRegion(4);
            AddTooltipRow(builder, "Distance:", distance.ToString("F0", CultureInfo.InvariantCulture) + " km");
            builder.CloseRegion();
            builder.OpenRegion(5);
            AddTooltipRow(builder, "Duration:", time.ToString("F1", CultureInfo.InvariantCulture) + " h");
            builder.CloseRegion();
            builder.OpenRegion(6);
            AddTooltipRow(builder, "Passengers:", passengers.ToString("F0", CultureInfo.InvariantCulture));
            builder.CloseRegion();
            builder.CloseElement();
            builder.CloseElement();
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.FindByName<IgbGeographicPolylineSeries>("gridSeries");
        gridSeries.TooltipTemplate = (context) => (builder) =>
        {
            dynamic gridline = context.Item;
            if (gridline == null)
            {
                return;
            }
            double degree = Convert.ToDouble(gridline.Degree);
            string direction = gridline.Direction;
            builder.OpenElement(0, "div");
            builder.OpenElement(1, "div");
            builder.AddAttribute(2, "style", "font-weight: 700");
            builder.AddContent(3, Math.Abs(degree).ToString("F1", CultureInfo.InvariantCulture) + "°" + direction);
            builder.CloseElement();
            builder.CloseElement();
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.FindByName<IgbGeographicSymbolSeries>("symbolSeries");
        symbolSeries.TooltipTemplate = (context) => (builder) =>
        {
            dynamic airport = context.Item;
            if (airport == null)
            {
                return;
            }
            string name = airport.Name;
            string country = airport.Country;
            double pop = Convert.ToDouble(airport.Pop);
            double flights = Convert.ToDouble(airport.Flights);
            builder.OpenElement(0, "div");
            builder.OpenRegion(1);
            AddTooltipTitle(builder, "City: " + name, null);
            builder.CloseRegion();
            builder.OpenElement(2, "div");
            builder.AddAttribute(3, "class", "tooltipBox");
            builder.OpenRegion(4);
            AddTooltipRow(builder, "Country:", country);
            builder.CloseRegion();
            builder.OpenRegion(5);
            AddTooltipRow(builder, "Population:", pop.ToString("F1", CultureInfo.InvariantCulture) + " M");
            builder.CloseRegion();
            builder.OpenRegion(6);
            AddTooltipRow(builder, "Flights:", flights.ToString("F0", CultureInfo.InvariantCulture));
            builder.CloseRegion();
            builder.CloseElement();
            builder.CloseElement();
        };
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
