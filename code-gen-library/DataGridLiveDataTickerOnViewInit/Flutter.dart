//begin imports
import 'package:igniteui_flutter_library/DataGridLiveState.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataGridLiveDataTickerOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridLiveDataTickerOnViewInit() {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).group(true);
  }
  //end eventHandler
}
