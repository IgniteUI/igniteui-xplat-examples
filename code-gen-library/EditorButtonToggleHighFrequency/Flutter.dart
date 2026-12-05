//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class EditorButtonToggleHighFrequency {
    //begin eventHandler
    void editorButtonToggleHighFrequency(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        final frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!;
        frequency.toggle();
        // The button names what it will do next.
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("ToggleUpdates")!.primitiveValue = frequency.runningText();
    }
    //end eventHandler
}
