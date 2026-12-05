//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
import 'package:igniteui_flutter_charts/src/igf-slice-click-event-args.dart' show IgfSliceClickEventArgsState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class PieChartExplosionSliceClick {
    //begin eventHandler
    void pieChartExplosionSliceClick(Object? sender, IgfSliceClickEventArgsState args) {
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out.
        var explode = !args.isExploded;
        if (CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("MultiSliceExplosionEditor")!.primitiveValue != true) {
            CodeGenHelper.getDescription<IgfPieChartState>("content")!.explodedSlices!.clear();
        }
        args.isExploded = explode;
    }
    //end eventHandler
}
