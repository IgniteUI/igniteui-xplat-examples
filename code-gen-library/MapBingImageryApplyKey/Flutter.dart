//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-bing-maps-map-imagery.dart' show IgfBingMapsMapImageryState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapBingImageryApplyKey {
    //begin eventHandler
    void mapBingImageryApplyKey(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        // The key row only holds what is typed: applying it on every keystroke would send metadata
        // requests with partial keys. Both maps show Bing imagery, so both are given the key.
        final keyEditor = CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("BingMapsKeyEditor")!;
        final key = ((keyEditor.primitiveValue as String?) ?? '').trim();
        final aerialMap = CodeGenHelper.getDescription<IgfGeographicMapState>("aboveContent")!;
        final roadMap = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;

        (aerialMap.backgroundContent as IgfBingMapsMapImageryState).apiKey = key;
        (roadMap.backgroundContent as IgfBingMapsMapImageryState).apiKey = key;
    }
    //end eventHandler
}
