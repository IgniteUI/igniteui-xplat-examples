//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcDataChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeChartZoomEnabled {
    //begin eventHandler
    // One switch for zooming in both directions, as the chart starts with both on.
    public editorChangeChartZoomEnabled(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        var enabled = !!args.newValue;
        chart.isHorizontalZoomEnabled = enabled;
        chart.isVerticalZoomEnabled = enabled;
    }
    //end eventHandler
}
