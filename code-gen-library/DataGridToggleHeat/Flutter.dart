//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart';
import 'package:igniteui_flutter_library/DataGridLiveState.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataGridToggleHeat {
  //begin eventHandler
  void dataGridToggleHeat(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).toggleHeat(args.newValue == true);
  }
  //end eventHandler
}
