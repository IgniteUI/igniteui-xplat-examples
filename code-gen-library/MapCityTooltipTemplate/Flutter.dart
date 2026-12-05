//begin template
//begin imports
import 'package:flutter/widgets.dart';
import 'package:igniteui_flutter_core/src/ChartToolTipAdapter.dart';
import 'package:igniteui_flutter_core/src/reflection.dart' show IReflectableData;
//end imports

class MapCityTooltipTemplate {
  //begin content
  void mapCityTooltipTemplate(
      Object? sender, ChartToolTipUpdatingEventArgs args) {
    final item = args.currentData?.item as IReflectableData?;
    if (item == null) return;
    // The city under the pointer, with the population its bubble is sized and coloured by
    // (in millions) and where it is.
    final population = (item.getValue('Population') as num).toDouble();
    args.currentView = Padding(
        padding: const EdgeInsets.all(5),
        child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('${item.getValue('Name')}',
                  style: const TextStyle(fontWeight: FontWeight.bold)),
              Text('Country: ${item.getValue('Country')}'),
              Text('Population: ${population.toStringAsFixed(1)} M'),
              Text('Latitude: ${_latitude(item.getValue('Y'))}'),
              Text('Longitude: ${_longitude(item.getValue('X'))}')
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
