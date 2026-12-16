//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-binding-event-args.dart';
//end imports

// Declared by the DataGridSampleCells supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridSampleCells.dart';

class DataGridPerformanceAvgSaleDataBound {
  //begin eventHandler
  void dataGridPerformanceAvgSaleDataBound(Object? sender, IgfDataBindingEventArgsState args) {
    DataGridSampleCells.heat(args, 'AvgSaleHeat');
  }
  //end eventHandler
}
