//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
//end imports

// Declared by the CategoryChartFrequencyData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartFrequencyData.dart' show CategoryChartFrequency;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class CategoryChartHighFrequencyOnViewDestroy {
    //begin eventHandler
    //Flutter: Action
    void categoryChartHighFrequencyOnViewDestroy() {
        CategoryChartFrequency.stop();
    }
    //end eventHandler
}
