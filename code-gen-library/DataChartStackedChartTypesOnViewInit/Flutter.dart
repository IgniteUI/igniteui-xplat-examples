//begin imports
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_charts/src/igf-category-x-axis.dart' show IgfCategoryXAxisState;
import 'package:igniteui_flutter_charts/src/igf-numeric-y-axis.dart' show IgfNumericYAxisState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataChartStackedChartTypesOnViewInit {
    //begin eventHandler
    // Both pairs of axes are declared so the series type editor can swap between them, but only the
    // pair the opening column stack is plotted against belongs on the chart; the bar pair is taken
    // off until a bar stack is picked.
    //Flutter: Action
    void dataChartStackedChartTypesOnViewInit() {
        final chart = CodeGenHelper.getDescription<IgfDataChartState>('content')!;
        final catXAxis = CodeGenHelper.findByName<IgfCategoryXAxisState>('catXAxis')!;
        final numYAxis = CodeGenHelper.findByName<IgfNumericYAxisState>('numYAxis')!;
        chart.axes!.clear();
        chart.axes!.add(catXAxis);
        chart.axes!.add(numYAxis);
    }
    //end eventHandler
}
