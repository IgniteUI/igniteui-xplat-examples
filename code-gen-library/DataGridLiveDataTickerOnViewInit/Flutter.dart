//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

// Declared by the DataGridLiveState supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridLiveState.dart';

class DataGridLiveDataTickerOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridLiveDataTickerOnViewInit() {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).group(true);
  }
  //end eventHandler
}
