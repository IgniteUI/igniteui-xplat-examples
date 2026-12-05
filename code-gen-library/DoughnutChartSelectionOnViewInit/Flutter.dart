//begin imports
import 'package:igniteui_flutter_charts/src/igf-ring-series.dart' show IgfRingSeriesState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/EnergyGlobalDemand.dart' show EnergyGlobalDemandItem;
//end imports

class DoughnutChartSelectionOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void doughnutChartSelectionOnViewInit() {
        // Match the native samples: initialize the readout; clicks select the slices.
        final series = CodeGenHelper.findByName<IgfRingSeriesState>("ringSeries")!;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        final data = series.dataSource;
        final item = data != null && data.length > 0 ? data[0] as EnergyGlobalDemandItem : null;
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("SelectedSlice")!.primitiveValue = item == null ? 'No Selection' : item.Category;
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("SelectedSliceValue")!.primitiveValue = item == null ? '0%' : '${item.Value.toStringAsFixed(0)}%';
    }
    //end eventHandler
}
