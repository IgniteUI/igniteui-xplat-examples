//begin imports
import 'dart:math' as math;
import 'package:igniteui_flutter_core/src/igf-rect-changed-event-args.dart' show IgfRectChangedEventArgsState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapNavigationWindowRectChanged
{
//begin eventHandler
    /// Each time the map's window moves, the panel reports where it now is: the geographic region it
    /// shows, the window itself as fractions of the world, and the window's position and scale. The
    /// window rect is the event's new value; the position is its top-left corner and the map's scale is
    /// the smaller of its width and height, which is what the map's actual window properties hold.
    void mapNavigationWindowRectChanged(Object? sender, IgfRectChangedEventArgsState args) {
        var map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        var windowRect = args.newRect;
        var geoRect = map.getGeographicFromZoom(windowRect);

        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("geographicRect")!.primitiveValue =
            "T: " + this.mapNavigationToLatitude(geoRect.top) +
            "  L: " + this.mapNavigationToLongitude(geoRect.left) +
            "  H: " + this.mapNavigationToLongitude(geoRect.height) +
            "  W: " + this.mapNavigationToLongitude(geoRect.width);
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("windowRect")!.primitiveValue =
            "T: " + windowRect.top.toStringAsFixed(4) +
            "  L: " + windowRect.left.toStringAsFixed(4) +
            "  H: " + windowRect.height.toStringAsFixed(4) +
            "  W: " + windowRect.width.toStringAsFixed(4);
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("windowPosition")!.primitiveValue =
            "Horizontal: " + windowRect.left.toStringAsFixed(4) +
            "  Vertical: " + windowRect.top.toStringAsFixed(4) +
            "  Scale: " + math.min(windowRect.width, windowRect.height).toStringAsFixed(4);
    }

    String mapNavigationToLongitude(double value) {
        var clamped = math.min(180.0, math.max(-180.0, value));
        return clamped.abs().toStringAsFixed(1) + (clamped > 0 ? "°E" : "°W");
    }

    String mapNavigationToLatitude(double value) {
        var clamped = math.min(90.0, math.max(-90.0, value));
        return clamped.abs().toStringAsFixed(1) + (clamped > 0 ? "°N" : "°S");
    }
//end eventHandler
}
