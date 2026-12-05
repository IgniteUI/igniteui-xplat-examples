//begin imports
import { IgcPieChartComponent, IgcSliceClickEventArgs } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class PieChartExplosionSliceClick {

    //begin eventHandler
    public pieChartExplosionSliceClick(sender: any, args: IgcSliceClickEventArgs): void {
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out.
        var explode = !args.isExploded;
        if (CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("MultiSliceExplosionEditor").primitiveValue !== true) {
            CodeGenHelper.getDescription<IgcPieChartComponent>("content").explodedSlices.clear();
        }
        args.isExploded = explode;
    }
    //end eventHandler
}
