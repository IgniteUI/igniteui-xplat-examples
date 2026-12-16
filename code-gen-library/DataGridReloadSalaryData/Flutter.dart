//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'dart:math' as math;
import './EmployeesSalesData.dart' show EmployeesSalesData;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridReloadSalaryData {
    //begin eventHandler
    final math.Random _random = math.Random();

    void dataGridReloadSalaryData(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final grid = CodeGenHelper.getDescription<IgfDataGridState>('content')!;
        final data = CodeGenHelper.findByName<EmployeesSalesData>('EmployeesSalesData')!;
        for (var index = 0; index < data.length; index++) {
            final item = data[index]!;
            item.salary = (60000 + _random.nextDouble() * 140000).roundToDouble();
            grid.notifySetItem(index, item, item);
        }
    }
    //end eventHandler
}
