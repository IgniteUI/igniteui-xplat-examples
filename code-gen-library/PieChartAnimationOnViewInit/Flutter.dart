//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
//end imports

// Declared by the PieChartAnimationUtility supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './PieChartAnimationUtility.dart' show PieChartAnimation;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class PieChartAnimationOnViewInit {
//begin eventHandler
    void pieChartAnimationOnViewInit() {
        PieChartAnimation.start(CodeGenHelper.getDescription<IgfPieChartState>('content')!);
    }
//end eventHandler
}
