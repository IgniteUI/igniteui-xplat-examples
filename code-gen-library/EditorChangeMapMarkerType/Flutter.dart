//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/MarkerType.dart' show MarkerType;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-geographic-marker-series.dart' show IgfGeographicMarkerSeriesState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeMapMarkerType
{
//begin eventHandler
    void editorChangeMapMarkerType(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        var markerTypeVal = MarkerType.tryParse(args.newValue as String, true);
        if (markerTypeVal == null) {
            throw ArgumentError.value(args.newValue, "newValue", "Not a marker type");
        }
        var series = map.series!;
        for (var i = 0; i < series.count; i++) {
            var markerSeries = series[i];
            if (markerSeries is IgfGeographicMarkerSeriesState) {
                markerSeries.markerType = markerTypeVal;
            }
        }
    }
//end eventHandler
}
