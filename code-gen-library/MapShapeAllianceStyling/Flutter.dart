//begin imports
import 'package:igniteui_flutter_charts/src/igf-assigning-shape-style-event-args.dart';
import 'package:igniteui_flutter_core/src/igf-shapefile-record.dart';
import 'package:igniteui_flutter_core/src/ShapefileRecord.dart';
import 'package:igniteui_flutter_core/src/IgfBrush.dart' show IgfSolidColorBrush;
//end imports

//begin eventHandler
void mapShapeAllianceStyling(Object? sender, IgfAssigningShapeStyleEventArgsState args) {
  // each country is coloured by the alliance it belongs to, read from the Alliance field of the
  // DBF file. The event covers a range of items rather than one, so the record is asked for by index.
  final record = args.getItems!(args.startIndex, args.endIndex)!.first;
  final alliance = record is IgfShapefileRecordState
      ? record.getFieldValue('Alliance')
      : (record as ShapefileRecord).getFieldValue('Alliance');
  final String fill;
  switch (alliance) {
    case 'NATO':
      fill = 'rgb(32, 146, 252)';
      break;
    case 'SCO':
      fill = 'rgb(252, 32, 32)';
      break;
    case 'ARAB LEAGUE':
      fill = 'rgb(14, 194, 14)';
      break;
    default:
      fill = 'rgb(146, 146, 146)';
  }
  args.fill = IgfSolidColorBrush.fromString(fill);
  args.stroke = IgfSolidColorBrush.fromString('black');
}
//end eventHandler
