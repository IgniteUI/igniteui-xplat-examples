//begin imports
import 'package:igniteui_flutter_charts/src/igf-pie-chart.dart' show IgfPieChartState;
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-button-click-event-args.dart' show IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState;
//end imports

// Declared by the PieChartAnimationUtility supporting item, which this item requires: in a generated sample
// those declarations are written beside the component, so there is no import of them there.
import './PieChartAnimationUtility.dart' show PieChartAnimation;

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class EditorButtonPieChartAnimation {
//begin eventHandler
    void editorButtonPieChartAnimation(Object? sender, IgfPropertyEditorPropertyDescriptionButtonClickEventArgsState args) {
        PieChartAnimation.toggle(CodeGenHelper.getDescription<IgfPieChartState>('content')!);
    }
//end eventHandler
}
