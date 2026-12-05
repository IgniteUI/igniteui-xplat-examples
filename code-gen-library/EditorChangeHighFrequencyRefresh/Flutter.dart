//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class EditorChangeHighFrequencyRefresh {
    //begin eventHandler
    void editorChangeHighFrequencyRefresh(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        final frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!;
        frequency.refreshMilliseconds = (args.newValue as num).toInt();
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("RefreshInfo")!.primitiveValue = frequency.refreshText();
        frequency.restartTimer(CodeGenHelper.getDescription<IgfCategoryChartState>("content")!);
    }
    //end eventHandler
}
