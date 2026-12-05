//begin imports
import 'package:igniteui_flutter_charts/src/igf-assigning-shape-style-event-args.dart';
import 'package:igniteui_flutter_core/src/igf-shapefile-record.dart';
import 'package:igniteui_flutter_core/src/ShapefileRecord.dart';
import 'package:igniteui_flutter_core/src/IgfBrush.dart' show IgfSolidColorBrush;
//end imports

//begin eventHandler
void mapShapeRoadCountryStyling(Object? sender, IgfAssigningShapeStyleEventArgsState args) {
  // highways (RoadType 1) and roads (RoadType 2) are drawn in the colour of the country they are
  // in, read from the Country field of the DBF file; every other record is left out of the map.
  // The event covers a range of items rather than one, so the record is asked for by index.
  final record = args.getItems!(args.startIndex, args.endIndex)!.first;
  final roadType = record is IgfShapefileRecordState
      ? record.getFieldValue('RoadType')
      : (record as ShapefileRecord).getFieldValue('RoadType');
  final country = record is IgfShapefileRecordState
      ? record.getFieldValue('Country')
      : (record as ShapefileRecord).getFieldValue('Country');
  args.strokeThickness = 2;
  if (roadType != 1 && roadType != 2) {
    args.opacity = 0;
  } else if (country == 'CAN') {
    args.stroke = IgfSolidColorBrush.fromString('rgba(252, 32, 32, 0.9)');
    args.opacity = 1;
  } else if (country == 'USA') {
    args.stroke = IgfSolidColorBrush.fromString('rgba(3, 121, 231, 0.9)');
    args.opacity = 1;
  } else if (country == 'MEX') {
    args.stroke = IgfSolidColorBrush.fromString('rgba(14, 194, 14, 0.9)');
    args.opacity = 1;
  } else {
    args.opacity = 0;
  }
}
//end eventHandler
