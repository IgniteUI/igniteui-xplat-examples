//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapDisplayEsriImageryOnViewInit
{
//begin eventHandler
    /// The three maps open on the same region, the Caribbean, so their imagery can be compared side by side.
    /// It is the views' initial state, so it is set once when they are ready, and a re-render cannot put it
    /// back over the user's zoom.
    //Flutter: Action
    void mapDisplayEsriImageryOnViewInit() {
        var region = ui.Rect.fromLTWH(-92.9, 5.4, 35.1, 25.8);
        CodeGenHelper.getDescription<IgfGeographicMapState>("leftContent")!.zoomToGeographic(region);
        CodeGenHelper.getDescription<IgfGeographicMapState>("content")!.zoomToGeographic(region);
        CodeGenHelper.getDescription<IgfGeographicMapState>("rightContent")!.zoomToGeographic(region);
    }
//end eventHandler
}
