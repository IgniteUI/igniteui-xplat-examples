//begin imports
import 'package:igniteui_flutter_core/src/igf-rect-changed-event-args.dart' show IgfRectChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/igf-series-viewer.dart' show IgfSeriesViewerState;
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_charts/src/igf-zoom-slider.dart' show IgfZoomSliderState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class ZoomSliderOverviewGridAreaChanged
{
//begin eventHandler
    // The main chart's plot area moved or resized: the zoom slider's track and the overview chart's plot
    // area are lined up under it, and the overview chart's plot area ends above the slider's bar.
    void zoomSliderOverviewGridAreaChanged(IgfSeriesViewerState sender, IgfRectChangedEventArgsState args) {
        var chart = CodeGenHelper.getDescription<IgfDataChartState>("content")!;
        var overviewChart = CodeGenHelper.getDescription<IgfDataChartState>("belowContent")!;
        var slider = CodeGenHelper.getDescription<IgfZoomSliderState>("belowContentOverlay")!;
        var plotArea = args.newRect;
        var insetLeft = plotArea.left;
        // With no right margin of its own, the chart leaves its automatic margin to the right of the plot
        // area, the room its last x-axis label needs.
        var insetRight = chart.rightMargin.isNaN ? chart.autoMarginWidth : chart.rightMargin;

        slider.startInset = insetLeft - slider.trackStartInset;
        slider.endInset = insetRight - slider.trackEndInset;

        overviewChart.leftMargin = insetLeft;
        overviewChart.rightMargin = insetRight;
        overviewChart.bottomMargin = slider.barExtent;
    }
//end eventHandler
}
