//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

// Declared by the CategoryChartFrequencyData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartFrequencyData.dart' show CategoryChartFrequency;

class EditorButtonToggleHighFrequency {
    //begin eventHandler
    void editorButtonToggleHighFrequency(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        CategoryChartFrequency.toggle();
    }
    //end eventHandler
}
