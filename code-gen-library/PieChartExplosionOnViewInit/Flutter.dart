//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class PieChartExplosionOnViewInit {
//begin eventHandler
    //Flutter: Action
    void pieChartExplosionOnViewInit() {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        var chart = CodeGenHelper.getDescription<IgfPieChartState>("content")!;
        chart.explodedSlices!.add(1);
        chart.explodedSlices!.add(2);
    }
//end eventHandler
}
