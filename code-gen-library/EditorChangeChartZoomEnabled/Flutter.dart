//begin imports
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeChartZoomEnabled {
    //begin eventHandler
    // One switch for zooming in both directions, as the chart starts with both on.
    void editorChangeChartZoomEnabled(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        final chart = CodeGenHelper.getDescription<IgfDataChartState>('content')!;
        final value = args.newValue;
        final enabled = value is bool && value;
        chart.isHorizontalZoomEnabled = enabled;
        chart.isVerticalZoomEnabled = enabled;
    }
    //end eventHandler
}
