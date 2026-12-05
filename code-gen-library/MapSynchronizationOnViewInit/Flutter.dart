//begin imports
import 'dart:ui' as ui;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapSynchronizationOnViewInit
{
//begin eventHandler
    /// Both maps open on Europe. They follow each other's window once the user moves either; their initial
    /// window is the views' state, so it is set once when they are ready, and a re-render cannot put it back
    /// over the user's zoom.
    //Flutter: Action
    void mapSynchronizationOnViewInit() {
        var region = ui.Rect.fromLTWH(-36.0, 31.0, 98.0, 38.0);
        CodeGenHelper.getDescription<IgfGeographicMapState>("content")!.zoomToGeographic(region);
        CodeGenHelper.getDescription<IgfGeographicMapState>("contentBottom")!.zoomToGeographic(region);
    }
//end eventHandler
}
