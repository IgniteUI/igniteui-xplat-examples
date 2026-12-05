//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapOverviewOnViewInit
{
//begin eventHandler
    /// The map opens on most of the inhabited world rather than on all of it, as fractions of the world's
    /// width and height. It is the view's initial state, so it is set once when the view is ready, and a
    /// re-render cannot put it back over the user's zoom.
    //Flutter: Action
    void mapOverviewOnViewInit() {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        map.updateZoomWindow(ui.Rect.fromLTWH(0.2, 0.1, 0.7, 0.7));
    }
//end eventHandler
}
