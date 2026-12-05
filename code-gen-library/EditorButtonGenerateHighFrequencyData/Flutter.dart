//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class EditorButtonGenerateHighFrequencyData {
    //begin eventHandler
    void editorButtonGenerateHighFrequencyData(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!.generate(CodeGenHelper.getDescription<IgfCategoryChartState>("content")!);
    }
    //end eventHandler
}
