//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

// Declared by the DataGridPerformanceTicker supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridPerformanceTicker.dart';

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridPerformanceTickerOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridPerformanceTickerOnViewInit() {
    final grid = CodeGenHelper.getDescription<IgfDataGridState>('content')!;
    CodeGenHelper.getSharedSupporting<DataGridPerformanceTicker>('DataGridPerformanceTicker')!.start(
        grid, () => identical(CodeGenHelper.getDescription<IgfDataGridState>('content'), grid));
  }
  //end eventHandler
}
