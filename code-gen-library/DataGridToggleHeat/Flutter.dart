//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
//end imports

// Declared by the DataGridLiveState supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridLiveState.dart';

class DataGridToggleHeat {
  //begin eventHandler
  void dataGridToggleHeat(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).toggleHeat(args.newValue == true);
  }
  //end eventHandler
}
