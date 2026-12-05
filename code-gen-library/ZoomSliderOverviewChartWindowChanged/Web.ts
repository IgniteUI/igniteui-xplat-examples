//begin imports
import { IgcDataChartComponent, IgcNumericXAxisComponent, IgcNumericYAxisComponent, IgcBubbleSeriesComponent, IgcZoomSliderComponent } from 'igniteui-webcomponents-charts';
import { IgcRectChangedEventArgs } from 'igniteui-webcomponents-core';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class ZoomSliderOverviewChartWindowChanged {
    //begin eventHandler
    // The main chart's window moved, by zooming the chart or through the zoom slider: the slider follows
    // the chart horizontally, and the chart's vertical window is fitted to the GDP of the countries whose
    // population is in view. Zoomed all the way out, the chart shows its full height.
    public zoomSliderOverviewChartWindowChanged(sender: any, args: IgcRectChangedEventArgs): void {
        const chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        const slider = CodeGenHelper.getDescription<IgcZoomSliderComponent>("belowContentOverlay");
        const xAxis = CodeGenHelper.findByName<IgcNumericXAxisComponent>("mainXAxis");
        const yAxis = CodeGenHelper.findByName<IgcNumericYAxisComponent>("mainYAxis");
        const highIncome = CodeGenHelper.findByName<IgcBubbleSeriesComponent>("mainHighIncomeSeries");
        const lowIncome = CodeGenHelper.findByName<IgcBubbleSeriesComponent>("mainLowIncomeSeries");
        const window = args.newRect;
        const tolerance = 0.000001;

        const sliderWindow = slider.windowRect;
        if (Math.abs(sliderWindow.left - window.left) > tolerance ||
            Math.abs(sliderWindow.width - window.width) > tolerance) {
            slider.windowRect = { left: window.left, top: 0, width: window.width, height: 1 };
        }

        let top = 0;
        let height = 1;
        const xMin = xAxis.actualMinimumValue;
        const xMax = xAxis.actualMaximumValue;
        const yMin = yAxis.actualMinimumValue;
        const yMax = yAxis.actualMaximumValue;
        if (window.width < 1 - tolerance && xMin > 0 && xMax > xMin && yMin > 0 && yMax > yMin) {
            // Both axes are logarithmic, so window fractions are fractions of the logarithmic range.
            const logXMin = Math.log(xMin);
            const logXRange = Math.log(xMax) - logXMin;
            const populationFrom = Math.exp(logXMin + window.left * logXRange);
            const populationTo = Math.exp(logXMin + (window.left + window.width) * logXRange);

            let gdpMin = Number.POSITIVE_INFINITY;
            let gdpMax = Number.NEGATIVE_INFINITY;
            for (const items of [highIncome.dataSource as any[], lowIncome.dataSource as any[]]) {
                for (const country of items) {
                    if (country.population >= populationFrom && country.population <= populationTo) {
                        gdpMin = Math.min(gdpMin, country.gdpTotal);
                        gdpMax = Math.max(gdpMax, country.gdpTotal);
                    }
                }
            }

            if (gdpMax >= gdpMin) {
                const logYMin = Math.log(yMin);
                const logYRange = Math.log(yMax) - logYMin;
                // A little room above and below, so the bubbles at the edges are not cut in half.
                const lower = Math.max(0, (Math.log(gdpMin) - logYMin) / logYRange - 0.05);
                const upper = Math.min(1, (Math.log(gdpMax) - logYMin) / logYRange + 0.05);
                top = 1 - upper;
                height = upper - lower;
            }
        }

        if (Math.abs(window.top - top) > tolerance || Math.abs(window.height - height) > tolerance) {
            chart.windowRect = { left: window.left, top: top, width: window.width, height: height };
        }
    }
    //end eventHandler
}
