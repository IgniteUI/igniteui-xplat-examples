//begin imports
import { IgcDataChartComponent } from 'igniteui-webcomponents-charts';
import { IgcRectChangedEventArgs } from 'igniteui-webcomponents-core';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class ZoomSliderOverviewSliderWindowChanged {
    //begin eventHandler
    // The zoom slider's range moved: the main chart shows the same horizontal range. Its vertical window
    // is fitted when the chart reports the change (ZoomSliderOverviewChartWindowChanged).
    public zoomSliderOverviewSliderWindowChanged(sender: any, args: IgcRectChangedEventArgs): void {
        const chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        const window = args.newRect;
        const chartWindow = chart.actualWindowRect;
        chart.windowRect = { left: window.left, top: chartWindow.top, width: window.width, height: chartWindow.height };
    }
    //end eventHandler
}
