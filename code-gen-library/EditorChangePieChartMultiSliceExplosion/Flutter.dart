//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangePieChartMultiSliceExplosion {
    //begin eventHandler
    void editorChangePieChartMultiSliceExplosion(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (args.newValue != true) {
            CodeGenHelper.getDescription<IgfPieChartState>("content")!.explodedSlices!.clear();
        }
    }
    //end eventHandler
}
