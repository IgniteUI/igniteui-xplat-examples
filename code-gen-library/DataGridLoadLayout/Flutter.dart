//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

// Declared by the DataGridLayoutState supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DataGridLayoutState.dart' show DataGridLayoutState;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridLoadLayout {
    //begin eventHandler
    void dataGridLoadLayout(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final state = CodeGenHelper.getSharedSupporting<DataGridLayoutState>('DataGridLayoutState')!;
        final layout = state.savedLayout;
        if (layout != null && layout.isNotEmpty) {
            CodeGenHelper.getDescription<IgfDataGridState>('content')!.loadLayout(layout);
        }
    }
    //end eventHandler
}
