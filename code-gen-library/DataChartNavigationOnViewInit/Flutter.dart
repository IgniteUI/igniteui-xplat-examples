//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataChartNavigationOnViewInit {
    //begin eventHandler
    // The chart opens zoomed in on the middle of the data, so the pan buttons have somewhere to move
    // the window to. Set once when the view is up rather than declared on the chart: a declared window
    // would be applied again whenever the chart is rendered again, undoing the reader's panning.
    //Flutter: Action
    void dataChartNavigationOnViewInit() {
        final chart = CodeGenHelper.getDescription<IgfDataChartState>('content')!;
        chart.windowRect = ui.Rect.fromLTWH(0.2, 0.2, 0.6, 0.6);
    }
    //end eventHandler
}
