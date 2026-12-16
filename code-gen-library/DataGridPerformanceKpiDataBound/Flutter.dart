//begin imports
import 'dart:ui' show Color;
import 'package:igniteui_flutter_core/src/IgfBrush.dart';
import 'package:igniteui_flutter_grid/src/igf-data-binding-event-args.dart';
//end imports

class DataGridPerformanceKpiDataBound {
  //begin eventHandler
  void dataGridPerformanceKpiDataBound(Object? sender, IgfDataBindingEventArgsState args) {
    final value = (args.resolvedValue as num).toDouble();
    // As the web and XAML handlers: a value in between leaves the cell's background as the grid
    // set it, rather than clearing it to no brush at all.
    if (value < 20) {
      args.cellInfo!.background = IgfSolidColorBrush(const Color(0xffff134a));
    } else if (value > 80) {
      args.cellInfo!.background = IgfSolidColorBrush(const Color(0xff4eb862));
    }
  }
  //end eventHandler
}
