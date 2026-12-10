//begin imports
import 'package:igniteui_flutter_grid/src/igf-template-column.dart' show IgfTemplateColumnState;
import 'package:igniteui_flutter_grid/src/igf-template-cell-updating-event-args.dart' show IgfTemplateCellUpdatingEventArgsState;
import 'package:igniteui_flutter_core/src/igf-grid-layout.dart' show IgfGridLayout;
//end imports

class DataGridTemplateGridLayout {
    //begin eventHandler
    void dataGridTemplateGridLayout(IgfTemplateColumnState sender, IgfTemplateCellUpdatingEventArgsState args) {
        // Each template cell shows a grid layout, the app's own content.
        if (args.content is! IgfGridLayout) {
            args.content = IgfGridLayout();
        }
    }
    //end eventHandler
}
