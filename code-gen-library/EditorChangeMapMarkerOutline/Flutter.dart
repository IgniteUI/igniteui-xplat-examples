//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_core/src/IgfBrush.dart' show IgfSolidColorBrush;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-geographic-marker-series.dart' show IgfGeographicMarkerSeriesState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeMapMarkerOutline
{
//begin eventHandler
    void editorChangeMapMarkerOutline(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        var brush = IgfSolidColorBrush.fromString(args.newValue.toString());
        var series = map.series!;
        for (var i = 0; i < series.count; i++) {
            var markerSeries = series[i];
            if (markerSeries is IgfGeographicMarkerSeriesState) {
                markerSeries.markerOutline = brush;
            }
        }
    }
//end eventHandler
}
