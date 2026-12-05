//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-open-street-map-imagery.dart' show IgfOpenStreetMapImageryState;
import 'package:igniteui_flutter_maps/src/igf-arc-gis-online-map-imagery.dart' show IgfArcGISOnlineMapImageryState;
import 'package:igniteui_flutter_maps/src/igf-azure-maps-imagery.dart' show IgfAzureMapsImageryState;
import 'package:igniteui_flutter_maps/src/AzureMapsImageryStyle.dart' show AzureMapsImageryStyle;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class EditorChangeImagerySource {
//begin eventHandler
    void editorChangeImagerySource(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        final source = args.newValue!.toString();
        if (source == 'OpenStreetMaps') {
            map.backgroundContent = IgfOpenStreetMapImageryState();
        } else if (source.startsWith('AzureMaps ')) {
            // Azure serves nothing without a key: the one typed into the key row, if any, goes with the
            // style. Traffic is street-level, so it opens on New York City; the rest on the United States.
            final style = source.substring(10);
            final keyEditor = CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("AzureMapsKeyEditor")!;
            map.backgroundContent = IgfAzureMapsImageryState()
                ..apiKey = ((keyEditor.primitiveValue as String?) ?? '').trim()
                ..imageryStyle = AzureMapsImageryStyle.tryParse(style, false)!;
            if (style.startsWith('Traffic')) {
                map.zoomToGeographic(ui.Rect.fromLTWH(-74.2591, 40.4774, 0.5587, 0.4402));
            } else {
                map.zoomToGeographic(ui.Rect.fromLTWH(-134.5, 16.0, 70.0, 37.0));
            }
        } else {
            map.backgroundContent = IgfArcGISOnlineMapImageryState()..mapServerUri = source;
        }
    }
//end eventHandler
}
