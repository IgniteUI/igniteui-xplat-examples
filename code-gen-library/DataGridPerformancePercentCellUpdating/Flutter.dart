//begin imports
import 'package:igniteui_flutter_grid/src/igf-template-cell-updating-event-args.dart';
//end imports

// Declared by the DataGridSampleCells supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridSampleCells.dart';

class DataGridPerformancePercentCellUpdating {
  //begin eventHandler
  void dataGridPerformancePercentCellUpdating(Object? sender, IgfTemplateCellUpdatingEventArgsState args) {
    DataGridSampleCells.change(args, percent: true);
  }
  //end eventHandler
}
