//begin imports
import 'package:igniteui_flutter_grid/src/igf-template-cell-updating-event-args.dart';
//end imports

// Declared by the DataGridSampleCells supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridSampleCells.dart';

class DataGridSalesGaugeTemplate {
  //begin eventHandler
  void dataGridSalesGaugeTemplate(Object? sender, IgfTemplateCellUpdatingEventArgsState args) {
    DataGridSampleCells.sales(args);
  }
  //end eventHandler
}
