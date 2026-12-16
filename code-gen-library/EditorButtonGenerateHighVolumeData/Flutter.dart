//begin imports
import 'package:igniteui_flutter_charts/src/igf-category-chart.dart' show IgfCategoryChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

// Declared by the CategoryChartVolumeData supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './CategoryChartVolumeData.dart' show CategoryChartVolumeData;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class EditorButtonGenerateHighVolumeData {
    //begin eventHandler
    void editorButtonGenerateHighVolumeData(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        CodeGenHelper.getDescription<IgfCategoryChartState>('content')!.dataSource = CategoryChartVolumeData.generate(CategoryChartVolumeData.count);
    }
    //end eventHandler
}
