//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
//end imports

// Declared by the CategoryChartVolumeData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartVolumeData.dart' show CategoryChartVolumeData;

class EditorChangeHighVolumeDataPoints {
    //begin eventHandler
    void editorChangeHighVolumeDataPoints(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        CategoryChartVolumeData.count = (args.newValue as num).toInt();
    }
    //end eventHandler
}
