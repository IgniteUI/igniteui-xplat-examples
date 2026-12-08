//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Navigation;
using Infragistics.Core;
using System;
//end imports

public class ZoomSliderOverviewChartWindowChanged
{
    //begin eventHandler
    //WPF: Infragistics.Controls.RectChangedEventHandler
    // The main chart's window moved, by zooming the chart or through the zoom slider: the slider follows
    // the chart horizontally, and the chart's vertical window is fitted to the GDP of the countries whose
    // population is in view. Zoomed all the way out, the chart shows its full height.
    public void ZoomSliderOverviewChartWindowChanged(object sender, RectChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var slider = CodeGenHelper.GetDescription<XamZoomSlider>("belowContentOverlay");
        var xAxis = CodeGenHelper.FindByName<NumericXAxis>("mainXAxis");
        var yAxis = CodeGenHelper.FindByName<NumericYAxis>("mainYAxis");
        var highIncome = CodeGenHelper.FindByName<BubbleSeries>("mainHighIncomeSeries");
        var lowIncome = CodeGenHelper.FindByName<BubbleSeries>("mainLowIncomeSeries");
        var window = args.NewRect;
        var tolerance = 0.000001;

        var sliderWindow = slider.WindowRect;
        if (Math.Abs(sliderWindow.Left - window.Left) > tolerance ||
            Math.Abs(sliderWindow.Width - window.Width) > tolerance)
        {
            slider.WindowRect = new Rect(window.Left, 0, window.Width, 1);
        }

        var top = 0.0;
        var height = 1.0;
        var xMin = xAxis.ActualMinimumValue;
        var xMax = xAxis.ActualMaximumValue;
        var yMin = yAxis.ActualMinimumValue;
        var yMax = yAxis.ActualMaximumValue;
        if (window.Width < 1 - tolerance && xMin > 0 && xMax > xMin && yMin > 0 && yMax > yMin)
        {
            // Both axes are logarithmic, so window fractions are fractions of the logarithmic range.
            var logXMin = Math.Log(xMin);
            var logXRange = Math.Log(xMax) - logXMin;
            var populationFrom = Math.Exp(logXMin + window.Left * logXRange);
            var populationTo = Math.Exp(logXMin + (window.Left + window.Width) * logXRange);

            var gdpMin = double.PositiveInfinity;
            var gdpMax = double.NegativeInfinity;
            foreach (var country in (CountryGdpHighIncome)highIncome.DataSource)
            {
                if (country.Population >= populationFrom && country.Population <= populationTo)
                {
                    gdpMin = Math.Min(gdpMin, country.GdpTotal);
                    gdpMax = Math.Max(gdpMax, country.GdpTotal);
                }
            }
            foreach (var country in (CountryGdpLowIncome)lowIncome.DataSource)
            {
                if (country.Population >= populationFrom && country.Population <= populationTo)
                {
                    gdpMin = Math.Min(gdpMin, country.GdpTotal);
                    gdpMax = Math.Max(gdpMax, country.GdpTotal);
                }
            }

            if (gdpMax >= gdpMin)
            {
                var logYMin = Math.Log(yMin);
                var logYRange = Math.Log(yMax) - logYMin;
                // A little room above and below, so the bubbles at the edges are not cut in half.
                var lower = Math.Max(0, (Math.Log(gdpMin) - logYMin) / logYRange - 0.05);
                var upper = Math.Min(1, (Math.Log(gdpMax) - logYMin) / logYRange + 0.05);
                top = 1 - upper;
                height = upper - lower;
            }
        }

        if (Math.Abs(window.Top - top) > tolerance || Math.Abs(window.Height - height) > tolerance)
        {
            chart.WindowRect = new Rect(window.Left, top, window.Width, height);
        }
    }
    //end eventHandler
}
