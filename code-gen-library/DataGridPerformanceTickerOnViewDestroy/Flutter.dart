//begin imports
//end imports

// Declared by the DataGridPerformanceTicker supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridPerformanceTicker.dart';

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridPerformanceTickerOnViewDestroy {
  //begin eventHandler
  //Flutter: Action
  void dataGridPerformanceTickerOnViewDestroy() {
    CodeGenHelper.getSharedSupporting<DataGridPerformanceTicker>('DataGridPerformanceTicker')!.stop();
  }
  //end eventHandler
}
