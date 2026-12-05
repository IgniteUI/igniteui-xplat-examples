//begin imports
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/DataGridPerformanceTicker.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart';
//end imports

class DataGridPerformanceTickerOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridPerformanceTickerOnViewInit() {
    final grid = CodeGenHelper.getDescription<IgfDataGridState>("content")!;
    CodeGenHelper.getSharedSupporting<DataGridPerformanceTicker>("DataGridPerformanceTicker")!.start(grid);
  }
  //end eventHandler
}
