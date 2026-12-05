//begin imports
import { IgcDataChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class DataChartNavigationOnViewInit {

    //begin eventHandler
    // The chart opens zoomed in on the middle of the data, so the pan buttons have somewhere to move
    // the window to. Set once when the view is up rather than declared on the chart: a declared window
    // would be applied again whenever the chart is rendered again, undoing the reader's panning.
    public dataChartNavigationOnViewInit(): void {
        var chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        chart.windowRect = { left: 0.2, top: 0.2, width: 0.6, height: 0.6 };
    }
    //end eventHandler
}
