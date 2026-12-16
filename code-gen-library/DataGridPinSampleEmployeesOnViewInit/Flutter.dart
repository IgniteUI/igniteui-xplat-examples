//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridPinSampleEmployeesOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void dataGridPinSampleEmployeesOnViewInit() {
        final grid = CodeGenHelper.getDescription<IgfDataGridState>('content')!;
        final data = CodeGenHelper.findByName<List<Object?>>('EmployeesSalesData')!;
        grid.pinnedItems!.addCollectionItem(data[2]);
        grid.pinnedItems!.addCollectionItem(data[4]);
    }
    //end eventHandler
}
