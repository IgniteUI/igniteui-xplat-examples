//begin imports
import { IgcDataChartComponent, IgcZoomSliderComponent } from 'igniteui-webcomponents-charts';
import { IgcRectChangedEventArgs } from 'igniteui-webcomponents-core';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class ZoomSliderOverviewGridAreaChanged {
    //begin eventHandler
    // The main chart's plot area moved or resized: the zoom slider's track and the overview chart's plot
    // area are lined up under it, and the overview chart's plot area ends above the slider's bar.
    public zoomSliderOverviewGridAreaChanged(sender: any, args: IgcRectChangedEventArgs): void {
        const chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        const overviewChart = CodeGenHelper.getDescription<IgcDataChartComponent>("belowContent");
        const slider = CodeGenHelper.getDescription<IgcZoomSliderComponent>("belowContentOverlay");
        const plotArea = args.newRect;
        const insetLeft = plotArea.left;
        // With no right margin of its own, the chart leaves its automatic margin to the right of the plot
        // area, the room its last x-axis label needs.
        const insetRight = isNaN(chart.rightMargin) ? chart.autoMarginWidth : chart.rightMargin;

        slider.startInset = insetLeft - slider.trackStartInset;
        slider.endInset = insetRight - slider.trackEndInset;

        overviewChart.leftMargin = insetLeft;
        overviewChart.rightMargin = insetRight;
        overviewChart.bottomMargin = slider.barExtent;
    }
    //end eventHandler
}
