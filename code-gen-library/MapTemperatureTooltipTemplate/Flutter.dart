//begin template
//begin imports
import 'package:flutter/widgets.dart';
import 'package:igniteui_flutter_core/src/ChartToolTipAdapter.dart';
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
//end imports

class MapTemperatureTooltipTemplate {
  //begin content
  void mapTemperatureTooltipTemplate(
      Object? sender, ChartToolTipUpdatingEventArgs args) {
    final item = args.currentData?.item as IReflectableData?;
    if (item == null) return;
    // The isotherm point under the pointer: the temperature it carries and where it is.
    final temperature = (item.getValue('Value') as num).toDouble();
    args.currentView = Padding(
        padding: const EdgeInsets.all(5),
        child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Temperature: ${temperature.toStringAsFixed(1)}°C'),
              Text('Latitude: ${_latitude(item.getValue('Lat'))}'),
              Text('Longitude: ${_longitude(item.getValue('Lon'))}')
            ]));
  }
  //end content

  //begin supportingMethods
  // The coordinates as a map reader names them: hemisphere letters rather than signs, and a
  // longitude of three figures loses its decimal.
  String _latitude(Object? value) {
    final latitude = (value as num).toDouble();
    return '${latitude.abs().toStringAsFixed(1)}°${latitude > 0 ? 'N' : 'S'}';
  }

  String _longitude(Object? value) {
    final longitude = (value as num).toDouble();
    final magnitude = longitude.abs();
    return '${magnitude.toStringAsFixed(magnitude < 100 ? 1 : 0)}${longitude > 0 ? '°E' : '°W'}';
  }
  //end supportingMethods
}
//end template
