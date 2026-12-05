//begin imports
import 'package:igniteui_flutter_charts/src/igf-ring-series.dart' show IgfRingSeriesState;
import 'package:igniteui_flutter_charts/src/igf-slice-click-event-args.dart' show IgfSliceClickEventArgsState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/EnergyGlobalDemand.dart' show EnergyGlobalDemandItem;
//end imports

class DoughnutChartSelectionSliceClick {
    //begin eventHandler
    void doughnutChartSelectionSliceClick(Object? sender, IgfSliceClickEventArgsState args) {
        final series = CodeGenHelper.findByName<IgfRingSeriesState>("ringSeries")!;
        final index = args.isSelected ? args.index : -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        final data = series.dataSource;
        final item = index >= 0 && data != null && index < data.length ? data[index] as EnergyGlobalDemandItem : null;
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("SelectedSlice")!.primitiveValue = item == null ? 'No Selection' : item.Category;
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("SelectedSliceValue")!.primitiveValue = item == null ? '0%' : '${item.Value.toStringAsFixed(0)}%';
    }
    //end eventHandler
}
