//begin imports
import { IgcPieChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class PieChartSelectionOnViewInit {

    //begin eventHandler
    public pieChartSelectionOnViewInit(): void {
        // The sample opens with the Lighting slice selected, so the selection styling is visible
        // before the reader clicks. The chart selects a slice by its data item, and matches it by
        // reference, so the item is taken from the data the chart was given.
        var chart = CodeGenHelper.getDescription<IgcPieChartComponent>("content");
        var data = chart.dataSource as any[];
        chart.selectedItem = data[3];
    }
    //end eventHandler
}
