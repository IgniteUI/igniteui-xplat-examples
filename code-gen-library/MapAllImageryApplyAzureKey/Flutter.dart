//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'package:igniteui_flutter_maps/src/igf-geographic-map.dart' show IgfGeographicMapState;
import 'package:igniteui_flutter_maps/src/igf-azure-maps-imagery.dart' show IgfAzureMapsImageryState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
//end imports

class MapAllImageryApplyAzureKey {
    //begin eventHandler
    void mapAllImageryApplyAzureKey(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. An Azure style chosen before the key was entered gets it now; the other
        // sources need no key, and an Azure style chosen later reads the key row itself.
        final keyEditor = CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("AzureMapsKeyEditor")!;
        final map = CodeGenHelper.getDescription<IgfGeographicMapState>("content")!;
        final azure = map.backgroundContent;
        if (azure is IgfAzureMapsImageryState) {
            azure.apiKey = ((keyEditor.primitiveValue as String?) ?? '').trim();
        }
    }
    //end eventHandler
}
