//begin imports
import 'package:igniteui_flutter_grid/src/igf-data-grid.dart';
import 'package:igniteui_flutter_grid/src/ColumnShowingAnimationMode.dart';
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DataGridColumnAnimationOnViewInit {
  //begin eventHandler
  //Flutter: Action
  void dataGridColumnAnimationOnViewInit() {
    CodeGenHelper.getDescription<IgfDataGridState>('content')!
        .columnAddingAnimationMode = ColumnShowingAnimationMode.slideFromLeft;
  }
  //end eventHandler
}
