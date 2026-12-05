//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-geographic-tile-series.dart' show IgfGeographicTileSeriesState;
import 'package:igniteui_flutter_maps/src/igf-azure-maps-imagery.dart' show IgfAzureMapsImageryState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapAzureImageryApplyKey {
    //begin eventHandler
    void mapAzureImageryApplyKey(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. Azure asks both the base map and the overlay drawn over it for the key.
        final keyEditor = CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("AzureMapsKeyEditor")!;
        final key = ((keyEditor.primitiveValue as String?) ?? '').trim();
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        final series = CodeGenHelper.findByName<IgfGeographicTileSeriesState>("imagerySeries")!;

        (map.backgroundContent as IgfAzureMapsImageryState).apiKey = key;
        (series.tileImagery as IgfAzureMapsImageryState).apiKey = key;
    }
    //end eventHandler
}
