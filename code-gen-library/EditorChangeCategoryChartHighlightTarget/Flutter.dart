//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeCategoryChartHighlightTarget
{
//begin eventHandler
    void editorChangeCategoryChartHighlightTarget(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        var chart = CodeGenHelper.getDescription<IgfCategoryChartState>("content")!;
        var target = args.newValue?.toString();
        chart.isSeriesHighlightingEnabled = target == "Series";
        chart.isItemHighlightingEnabled = target == "Item";
        chart.isCategoryHighlightingEnabled = target == "Category";
    }
//end eventHandler
}
