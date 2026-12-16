//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart' show IgfDataGridState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridShowLastHiddenColumn {
    //begin eventHandler
    void dataGridShowLastHiddenColumn(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final grid = CodeGenHelper.getDescription<IgfDataGridState>('content')!;
        final columns = grid.columns!;
        for (var index = columns.count - 1; index >= 0; index--) {
            final column = columns[index]!;
            if (column.isHidden) {
                column.isHidden = false;
                break;
            }
        }
    }
    //end eventHandler
}
