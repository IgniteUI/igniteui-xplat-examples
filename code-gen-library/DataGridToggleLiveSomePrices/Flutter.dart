//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart';
import 'package:igniteui_flutter_library/DataGridLiveState.dart';
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class DataGridToggleLiveSomePrices {
  //begin eventHandler
  void dataGridToggleLiveSomePrices(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
    DataGridLiveState.of(CodeGenHelper.getDescription<IgfDataGridState>('content')!).toggle(false,
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>('LiveAllPricesEditor'),
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>('LiveSomePricesEditor'));
  }
  //end eventHandler
}
