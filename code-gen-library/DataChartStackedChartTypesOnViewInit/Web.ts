//begin imports
import { IgcDataChartComponent, IgcCategoryXAxisComponent, IgcNumericYAxisComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class DataChartStackedChartTypesOnViewInit {

    //begin eventHandler
    // Both pairs of axes are declared so the series type editor can swap between them, but only the
    // pair the opening column stack is plotted against belongs on the chart; the bar pair is taken
    // off until a bar stack is picked.
    public dataChartStackedChartTypesOnViewInit(): void {
        var chart = CodeGenHelper.getDescription<IgcDataChartComponent>("content");
        var catXAxis = CodeGenHelper.findByName<IgcCategoryXAxisComponent>("catXAxis");
        var numYAxis = CodeGenHelper.findByName<IgcNumericYAxisComponent>("numYAxis");
        chart.axes.clear();
        chart.axes.add(catXAxis);
        chart.axes.add(numYAxis);
    }
    //end eventHandler
}
