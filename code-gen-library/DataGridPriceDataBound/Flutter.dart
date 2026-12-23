//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-binding-event-args.dart';
import 'package:igniteui_flutter_library/DataGridSampleCells.dart';
import 'package:igniteui_flutter_library/DataGridLiveState.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataGridPriceDataBound {
  //begin eventHandler
  void dataGridPriceDataBound(Object? sender, IgfDataBindingEventArgsState args) {
    DataGridSampleCells.heat(args, 'PriceHeat', transparent: true,
        enabled: DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).useHeat);
  }
  //end eventHandler
}
