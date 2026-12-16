//begin imports
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class EditorButtonChartPanRight {
    //begin eventHandler
    void editorButtonChartPanRight(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final chart = CodeGenHelper.getDescription<IgfDataChartState>('content')!;
        chart.windowPositionHorizontal = chart.actualWindowPositionHorizontal + 0.05;
    }
    //end eventHandler
}
