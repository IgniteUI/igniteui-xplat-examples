//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-azure-maps-imagery.dart' show IgfAzureMapsImageryState;
import 'package:igniteui_flutter_maps/src/AzureMapsImageryStyle.dart' show AzureMapsImageryStyle;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapAzureImageryStyleChanged {
    //begin eventHandler
    void mapAzureImageryStyleChanged(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        // The row sets the overlay's style itself; what goes under it and where to look depend on
        // the style. Traffic and weather read best over dark grey, everything else over satellite.
        // Traffic is street-level, so it opens on New York City; the rest open on the United States.
        final style = args.newValue!.toString();
        final isTraffic = style.startsWith('Traffic');
        final isWeather = style.startsWith('Weather');
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;

        final background = map.backgroundContent as IgfAzureMapsImageryState;
        background.imageryStyle = isTraffic || isWeather ? AzureMapsImageryStyle.darkGrey : AzureMapsImageryStyle.satellite;

        if (isTraffic) {
            map.zoomToGeographic(ui.Rect.fromLTWH(-74.2591, 40.4774, 0.5587, 0.4402));
        } else {
            map.zoomToGeographic(ui.Rect.fromLTWH(-134.5, 16.0, 70.0, 37.0));
        }
    }
    //end eventHandler
}
