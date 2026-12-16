//begin imports
import 'package:igniteui_flutter_charts/src/igf-data-legend.dart' show IgfDataLegendState;
import 'package:igniteui_flutter_core/src/igf-date-time-format-specifier.dart' show IgfDateTimeFormatSpecifierState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class TestsAddDataLegendHeaderFormatSpecfierLongWeekday
{
//begin eventHandler
//Flutter: Action
    void testsAddDataLegendHeaderFormatSpecfierLongWeekday() {
        // TODO: long weekday cannot currently be set in WPF
        var legend = CodeGenHelper.getDescription<IgfDataLegendState>("secondary")!;
        var spec = IgfDateTimeFormatSpecifierState();
        spec.locale = "en-US";
        spec.dateStyle = "short";
        legend.headerFormatSpecifiers = <Object?>[spec];
    }
//end eventHandler
}
