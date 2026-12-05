//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map-imagery.dart' show IgfGeographicMapImageryState;
import 'package:igniteui_flutter_maps/src/igf-open-street-map-imagery.dart' show IgfOpenStreetMapImageryState;
import 'package:igniteui_flutter_maps/src/igf-arc-gis-online-map-imagery.dart' show IgfArcGISOnlineMapImageryState;
import 'package:igniteui_flutter_maps/src/igf-azure-maps-imagery.dart' show IgfAzureMapsImageryState;
import 'package:igniteui_flutter_maps/src/AzureMapsImageryStyle.dart' show AzureMapsImageryStyle;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'dart:ui' as ui;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapOfflineImagerySourceChanged {
  //begin eventHandler
  void mapOfflineImagerySourceChanged(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
    final map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
    final response = CodeGenHelper.findByName<dynamic>("MapOfflineImageryResponse");
    if (response == null) throw StateError('The sidecar offline imagery response handler is not bound.');
    final source = args.newValue!.toString();
    final IgfGeographicMapImageryState imagery;
    final isAzure = source.startsWith('AzureMaps ');
    if (source == 'OpenStreetMaps') {
      imagery = IgfOpenStreetMapImageryState();
    } else if (isAzure) {
      imagery = IgfAzureMapsImageryState();
    } else {
      imagery = IgfArcGISOnlineMapImageryState();
    }
    imagery.isDryRun = true;
    imagery.dryRunRequest = response;
    if (imagery is IgfArcGISOnlineMapImageryState) imagery.mapServerUri = source;
    if (imagery is IgfAzureMapsImageryState) {
      final keyEditor = CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("AzureMapsKeyEditor")!;
      imagery.apiKey = ((keyEditor.primitiveValue as String?) ?? '').trim();
      imagery.imageryStyle = AzureMapsImageryStyle.tryParse(source.substring(10), false)!;
    }
    map.backgroundContent = imagery;
    if (isAzure) {
      if (source.startsWith('AzureMaps Traffic')) {
        map.zoomToGeographic(ui.Rect.fromLTWH(-74.2591, 40.4774, 0.5587, 0.4402));
      } else {
        map.zoomToGeographic(ui.Rect.fromLTWH(-134.5, 16.0, 70.0, 37.0));
      }
    }
  }
  //end eventHandler
}
