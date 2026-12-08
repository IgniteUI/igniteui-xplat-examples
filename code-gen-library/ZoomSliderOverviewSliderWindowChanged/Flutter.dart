//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_core/src/igf-rect-changed-event-args.dart' show IgfRectChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_charts/src/igf-zoom-slider.dart' show IgfZoomSliderState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class ZoomSliderOverviewSliderWindowChanged
{
//begin eventHandler
    // The zoom slider's range moved: the main chart shows the same horizontal range. Its vertical window
    // is fitted when the chart reports the change (ZoomSliderOverviewChartWindowChanged).
    void zoomSliderOverviewSliderWindowChanged(IgfZoomSliderState sender, IgfRectChangedEventArgsState args) {
        var chart = CodeGenHelper.getDescription<IgfDataChartState>("content")!;
        var window = args.newRect;
        var chartWindow = chart.actualWindowRect;
        chart.windowRect = ui.Rect.fromLTWH(window.left, chartWindow.top, window.width, chartWindow.height);
    }
//end eventHandler
}
