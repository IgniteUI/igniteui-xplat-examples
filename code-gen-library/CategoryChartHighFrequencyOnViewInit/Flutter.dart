//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class CategoryChartHighFrequencyOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void categoryChartHighFrequencyOnViewInit() {
        final frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!;
        final chart = CodeGenHelper.getDescription<IgfCategoryChartState>("content")!;
        frequency.generate(chart);
        frequency.restartTimer(chart);
        // The readouts start from the figures the chart was generated with. The button already reads
        // Start, as the chart starts still.
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("RefreshInfo")!.primitiveValue = frequency.refreshText();
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("DataPointsInfo")!.primitiveValue = frequency.pointsText();
    }
    //end eventHandler
}
