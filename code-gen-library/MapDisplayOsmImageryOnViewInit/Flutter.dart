//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapDisplayOsmImageryOnViewInit
{
//begin eventHandler
    /// The map opens on the whole inhabited world, from the Pacific to Japan and from Antarctica to the
    /// Arctic, without the empty polar margins. It is the view's initial state, so it is set once when the
    /// view is ready, and a re-render cannot put it back over the user's zoom.
    //Flutter: Action
    void mapDisplayOsmImageryOnViewInit() {
        var region = ui.Rect.fromLTWH(-150.0, -60.0, 315.0, 140.0);
        CodeGenHelper.getDescription<IgfGeographicMapState>("content")!.zoomToGeographic(region);
    }
//end eventHandler
}
