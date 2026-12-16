//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
//end imports

// Declared by the CategoryChartFrequencyData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartFrequencyData.dart' show CategoryChartFrequency;

class EditorChangeHighFrequencyPoints {
    //begin eventHandler
    void editorChangeHighFrequencyPoints(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        CategoryChartFrequency.points = (args.newValue as num).toInt();
    }
    //end eventHandler
}
