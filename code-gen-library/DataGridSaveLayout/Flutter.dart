//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

// Declared by the DataGridLayoutState supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridLayoutState.dart' show DataGridLayoutState;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridSaveLayout {
    //begin eventHandler
    void dataGridSaveLayout(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final grid = CodeGenHelper.getDescription<IgfDataGridState>('content')!;
        final state = CodeGenHelper.getSharedSupporting<DataGridLayoutState>('DataGridLayoutState')!;
        state.savedLayout = grid.saveLayout();
    }
    //end eventHandler
}
