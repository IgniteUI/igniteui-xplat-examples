//begin imports
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class CategoryChartHighFrequencyOnViewDestroy {
    //begin eventHandler
    void categoryChartHighFrequencyOnViewDestroy() {
        CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!.stop();
    }
    //end eventHandler
}
