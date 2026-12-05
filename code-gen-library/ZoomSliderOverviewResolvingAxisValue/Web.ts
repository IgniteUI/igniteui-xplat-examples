//begin imports
import { IgcNumericXAxisComponent, IgcZoomSliderResolvingAxisValueEventArgs } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class ZoomSliderOverviewResolvingAxisValue {
    //begin eventHandler
    // The zoom slider's thumb callouts show the population at the thumb, abbreviated (e.g. 25.3M), read
    // off the main chart's logarithmic population axis.
    public zoomSliderOverviewResolvingAxisValue(sender: any, args: IgcZoomSliderResolvingAxisValueEventArgs): void {
        const xAxis = CodeGenHelper.findByName<IgcNumericXAxisComponent>("mainXAxis");
        const min = xAxis.actualMinimumValue;
        const max = xAxis.actualMaximumValue;
        if (!(min > 0 && max > min)) {
            return;
        }
        const logMin = Math.log(min);
        let value = Math.exp(logMin + args.position * (Math.log(max) - logMin));

        const suffixes = ["", "K", "M", "B", "T"];
        let suffix = 0;
        while (value >= 1000 && suffix < suffixes.length - 1) {
            value = value / 1000;
            suffix++;
        }
        args.value = (Math.round(value * 10) / 10) + suffixes[suffix];
    }
    //end eventHandler
}
