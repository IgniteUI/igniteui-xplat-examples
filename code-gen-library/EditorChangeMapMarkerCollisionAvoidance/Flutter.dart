//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/CollisionAvoidanceType.dart' show CollisionAvoidanceType;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-geographic-symbol-series.dart' show IgfGeographicSymbolSeriesState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeMapMarkerCollisionAvoidance
{
//begin eventHandler
    void editorChangeMapMarkerCollisionAvoidance(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        var collisionAvoidance = CollisionAvoidanceType.tryParse(args.newValue as String, true);
        if (collisionAvoidance == null) {
            throw ArgumentError.value(args.newValue, "newValue", "Not a collision avoidance type");
        }
        var series = map.series!;
        for (var i = 0; i < series.count; i++) {
            var symbolSeries = series[i];
            if (symbolSeries is IgfGeographicSymbolSeriesState) {
                symbolSeries.markerCollisionAvoidance = collisionAvoidance;
            }
        }
    }
//end eventHandler
}
