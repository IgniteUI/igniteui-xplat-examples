//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
//end imports

// Declared by the CategoryChartFrequencyData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartFrequencyData.dart' show CategoryChartFrequency;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class EditorChangeHighFrequencyRefresh {
    //begin eventHandler
    void editorChangeHighFrequencyRefresh(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        CategoryChartFrequency.refreshMilliseconds = (args.newValue as num).toInt();
        final chart = CodeGenHelper.getDescription<IgfCategoryChartState>('content')!;
        CategoryChartFrequency.restartTimer(
            chart, () => identical(CodeGenHelper.getDescription<IgfCategoryChartState>('content'), chart));
    }
    //end eventHandler
}
