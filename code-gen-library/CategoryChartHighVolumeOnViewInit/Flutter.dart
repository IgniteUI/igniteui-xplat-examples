//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
//end imports

// Declared by the CategoryChartVolumeData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartVolumeData.dart' show CategoryChartVolumeData;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class CategoryChartHighVolumeOnViewInit {
    //begin eventHandler
    //Flutter: Action
    void categoryChartHighVolumeOnViewInit() {
        CodeGenHelper.getDescription<IgfCategoryChartState>('content')!.dataSource = CategoryChartVolumeData.generate(CategoryChartVolumeData.count);
    }
    //end eventHandler
}
