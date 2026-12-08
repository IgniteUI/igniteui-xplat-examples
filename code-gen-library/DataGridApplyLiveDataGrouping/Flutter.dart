//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart';
import 'package:igniteui_flutter_library/DataGridLiveState.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataGridApplyLiveDataGrouping {
  //begin eventHandler
  void dataGridApplyLiveDataGrouping(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).group(args.newValue == true);
  }
  //end eventHandler
}
