//begin imports
import 'package:igniteui_flutter_charts/src/igf-ring-series.dart' show IgfRingSeriesState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
//end imports

// Declared by the DoughnutChartSelectionUtility supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './DoughnutChartSelectionUtility.dart' show DoughnutChartSelectionReadout;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class DoughnutChartSelectionOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void doughnutChartSelectionOnViewInit() {
        // Match the native samples: initialize the readout; clicks select the slices.
        DoughnutChartSelectionReadout.show(
            CodeGenHelper.findByName<IgfRingSeriesState>('ringSeries')!,
            CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>('SelectedSlice')!,
            0);
    }
    //end eventHandler
}
