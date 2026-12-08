//begin imports
import 'dart:math' as math;
import 'dart:ui' as ui;
import 'package:igniteui_flutter_core/src/igf-rect-changed-event-args.dart' show IgfRectChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/igf-series-viewer.dart' show IgfSeriesViewerState;
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_charts/src/igf-zoom-slider.dart' show IgfZoomSliderState;
import 'package:igniteui_flutter_charts/src/igf-numeric-x-axis.dart' show IgfNumericXAxisState;
import 'package:igniteui_flutter_charts/src/igf-numeric-y-axis.dart' show IgfNumericYAxisState;
import 'package:igniteui_flutter_charts/src/igf-bubble-series.dart' show IgfBubbleSeriesState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import './CountryGdpHighIncome.dart' show CountryGdpHighIncomeItem;
import './CountryGdpLowIncome.dart' show CountryGdpLowIncomeItem;
//end imports

class ZoomSliderOverviewChartWindowChanged
{
//begin eventHandler
    // The main chart's window moved, by zooming the chart or through the zoom slider: the slider follows
    // the chart horizontally, and the chart's vertical window is fitted to the GDP of the countries whose
    // population is in view. Zoomed all the way out, the chart shows its full height.
    void zoomSliderOverviewChartWindowChanged(IgfSeriesViewerState sender, IgfRectChangedEventArgsState args) {
        var chart = CodeGenHelper.getDescription<IgfDataChartState>("content")!;
        var slider = CodeGenHelper.getDescription<IgfZoomSliderState>("belowContentOverlay")!;
        var xAxis = CodeGenHelper.findByName<IgfNumericXAxisState>("mainXAxis")!;
        var yAxis = CodeGenHelper.findByName<IgfNumericYAxisState>("mainYAxis")!;
        var highIncome = CodeGenHelper.findByName<IgfBubbleSeriesState>("mainHighIncomeSeries")!;
        var lowIncome = CodeGenHelper.findByName<IgfBubbleSeriesState>("mainLowIncomeSeries")!;
        var window = args.newRect;
        var tolerance = 0.000001;

        var sliderWindow = slider.windowRect;
        if ((sliderWindow.left - window.left).abs() > tolerance ||
            (sliderWindow.width - window.width).abs() > tolerance) {
            slider.windowRect = ui.Rect.fromLTWH(window.left, 0, window.width, 1);
        }

        var top = 0.0;
        var height = 1.0;
        var xMin = xAxis.actualMinimumValue;
        var xMax = xAxis.actualMaximumValue;
        var yMin = yAxis.actualMinimumValue;
        var yMax = yAxis.actualMaximumValue;
        if (window.width < 1 - tolerance && xMin > 0 && xMax > xMin && yMin > 0 && yMax > yMin) {
            // Both axes are logarithmic, so window fractions are fractions of the logarithmic range.
            var logXMin = math.log(xMin);
            var logXRange = math.log(xMax) - logXMin;
            var populationFrom = math.exp(logXMin + window.left * logXRange);
            var populationTo = math.exp(logXMin + (window.left + window.width) * logXRange);

            var gdpMin = double.infinity;
            var gdpMax = double.negativeInfinity;
            for (var item in highIncome.dataSource!) {
                var country = item as CountryGdpHighIncomeItem;
                var population = (country.population as num).toDouble();
                var gdp = (country.gdpTotal as num).toDouble();
                if (population >= populationFrom && population <= populationTo) {
                    gdpMin = math.min(gdpMin, gdp);
                    gdpMax = math.max(gdpMax, gdp);
                }
            }
            for (var item in lowIncome.dataSource!) {
                var country = item as CountryGdpLowIncomeItem;
                var population = (country.population as num).toDouble();
                var gdp = (country.gdpTotal as num).toDouble();
                if (population >= populationFrom && population <= populationTo) {
                    gdpMin = math.min(gdpMin, gdp);
                    gdpMax = math.max(gdpMax, gdp);
                }
            }

            if (gdpMax >= gdpMin) {
                var logYMin = math.log(yMin);
                var logYRange = math.log(yMax) - logYMin;
                // A little room above and below, so the bubbles at the edges are not cut in half.
                var lower = math.max(0.0, (math.log(gdpMin) - logYMin) / logYRange - 0.05);
                var upper = math.min(1.0, (math.log(gdpMax) - logYMin) / logYRange + 0.05);
                top = 1 - upper;
                height = upper - lower;
            }
        }

        if ((window.top - top).abs() > tolerance || (window.height - height).abs() > tolerance) {
            chart.windowRect = ui.Rect.fromLTWH(window.left, top, window.width, height);
        }
    }
//end eventHandler
}
