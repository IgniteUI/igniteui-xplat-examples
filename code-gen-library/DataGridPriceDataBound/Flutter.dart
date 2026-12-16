//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-binding-event-args.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

// Declared by the DataGridSampleCells supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridSampleCells.dart';
// Declared by the DataGridLiveState supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridLiveState.dart';

class DataGridPriceDataBound {
  //begin eventHandler
  void dataGridPriceDataBound(Object? sender, IgfDataBindingEventArgsState args) {
    DataGridSampleCells.heat(args, 'PriceHeat', transparent: true,
        enabled: DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).useHeat);
  }
  //end eventHandler
}
