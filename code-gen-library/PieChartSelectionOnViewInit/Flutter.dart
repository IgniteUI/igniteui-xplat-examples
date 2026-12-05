//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class PieChartSelectionOnViewInit {
//begin eventHandler
    //Flutter: Action
    void pieChartSelectionOnViewInit() {
        // The sample opens with the Lighting slice selected, so the selection styling is visible
        // before the reader clicks. The chart selects a slice by its data item, and matches it by
        // reference, so the item is taken from the data the chart was given.
        var chart = CodeGenHelper.getDescription<IgfPieChartState>("content")!;
        chart.selectedItem = chart.dataSource![3];
    }
//end eventHandler
}
