//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description.dart' show IgfPropertyEditorPropertyDescriptionState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;
import 'package:igniteui_flutter_library/CategoryChartFrequency.dart' show CategoryChartFrequency;
//end imports

class EditorChangeHighFrequencyPoints {
    //begin eventHandler
    void editorChangeHighFrequencyPoints(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        final frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency")!;
        frequency.points = (args.newValue as num).toInt();
        CodeGenHelper.findByName<IgfPropertyEditorPropertyDescriptionState>("DataPointsInfo")!.primitiveValue = frequency.pointsText();
    }
    //end eventHandler
}
