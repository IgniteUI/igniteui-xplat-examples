//begin imports
import 'package:igniteui_flutter_layouts/src/igf-property-editor-property-description-changed-event-args.dart' show IgfPropertyEditorPropertyDescriptionChangedEventArgsState;
import 'package:igniteui_flutter_charts/src/igf-data-chart.dart' show IgfDataChartState;
//end imports

import 'package:igniteui_flutter_library/libraryManager.dart' show CodeGenHelper;

class EditorChangeReplayTransitionIn
{
//begin eventHandler
    void editorChangeReplayTransitionIn(Object? sender, IgfPropertyEditorPropertyDescriptionChangedEventArgsState args) {
        var series = CodeGenHelper.getDescription<IgfDataChartState>("content")!.series!;
        for (var i = 0; i < series.count; i++) {
            series[i]!.replayTransitionIn();
        }
    }
//end eventHandler
}
