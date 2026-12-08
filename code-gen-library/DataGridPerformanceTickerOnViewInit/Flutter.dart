//begin imports
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/DataGridPerformanceTicker.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

class DataGridPerformanceTickerOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridPerformanceTickerOnViewInit() {
    CodeGenHelper.getSharedSupporting<DataGridPerformanceTicker>('DataGridPerformanceTicker')!.start(CodeGenHelper.getDescription<IgfDataGridState>('content')!);
  }
  //end eventHandler
}
