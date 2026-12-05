//begin imports
import { IgcPieChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class PieChartExplosionOnViewInit {

    //begin eventHandler
    public pieChartExplosionOnViewInit(): void {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        var chart = CodeGenHelper.getDescription<IgcPieChartComponent>("content");
        chart.explodedSlices.add(1);
        chart.explodedSlices.add(2);
    }
    //end eventHandler
}
