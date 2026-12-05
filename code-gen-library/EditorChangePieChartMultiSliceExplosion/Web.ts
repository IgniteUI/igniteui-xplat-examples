//begin imports
import { IgcPieChartComponent } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangePieChartMultiSliceExplosion {
    //begin eventHandler
    public editorChangePieChartMultiSliceExplosion(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (args.newValue !== true) {
            CodeGenHelper.getDescription<IgcPieChartComponent>("content").explodedSlices.clear();
        }
    }
    //end eventHandler
}
