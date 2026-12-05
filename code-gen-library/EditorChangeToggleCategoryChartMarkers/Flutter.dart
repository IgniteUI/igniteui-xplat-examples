//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_charts/src/MarkerType.dart' show MarkerType;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeToggleCategoryChartMarkers
{
//begin eventHandler
    void editorChangeToggleCategoryChartMarkers(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        // Checked shows a circle on every point; unchecked takes the markers away.
        var chart = CodeGenHelper.getDescription<IgfCategoryChartState>("content")!;
        var value = args.newValue;
        var visible = value is bool && value;
        chart.markerTypes!.clear();
        chart.markerTypes!.add(visible ? MarkerType.circle : MarkerType.none);
    }
//end eventHandler
}
