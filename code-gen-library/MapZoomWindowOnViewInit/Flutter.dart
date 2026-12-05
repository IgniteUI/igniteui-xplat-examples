//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapZoomWindowOnViewInit
{
//begin eventHandler
    /// The map opens on the populated middle of the world rather than on all of it: the window is the
    /// part of the world shown, as fractions of its width and height. It is the view's initial state,
    /// so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
    //Flutter: Action
    void mapZoomWindowOnViewInit() {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        map.updateZoomWindow(ui.Rect.fromLTWH(0.2, 0.1, 0.6, 0.6));
    }
//end eventHandler
}
