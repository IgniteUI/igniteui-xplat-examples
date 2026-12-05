//begin template
//begin imports
import 'package:flutter/widgets.dart';
import 'package:igniteui_flutter_core/src/ChartToolTipAdapter.dart';
//end imports

class MapContourTooltipTemplate {
  //begin content
  void mapContourTooltipTemplate(
      Object? sender, ChartToolTipUpdatingEventArgs args) {
    // A contour line has no data item of its own: what the series hands the tooltip is the
    // value the hovered line is drawn at, which here is a temperature.
    final value = args.currentData?.item as num?;
    if (value == null) return;
    args.currentView = Padding(
        padding: const EdgeInsets.all(5),
        child: Text('Temperature: ${value.toDouble().toStringAsFixed(1)}°C'));
  }
  //end content
}
//end template
