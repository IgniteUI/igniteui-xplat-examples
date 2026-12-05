//begin imports
import { IgcCategoryChartComponent } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

// Declared by the CategoryChartFrequency supporting item, which this item requires: in a
// generated sample that type is written beside the component, so there is no import of it there.
import { CategoryChartFrequency } from '../CategoryChartFrequency/Web';

export class CategoryChartHighFrequencyOnViewInit {

    //begin eventHandler
    public categoryChartHighFrequencyOnViewInit(): void {
        var frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        var chart = CodeGenHelper.getDescription<IgcCategoryChartComponent>("content");
        frequency.generate(chart);
        frequency.restartTimer(chart);
        // The readouts start from the figures the chart was generated with. The button already reads
        // Start, as the chart starts still.
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("RefreshInfo").primitiveValue = frequency.refreshText();
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("DataPointsInfo").primitiveValue = frequency.pointsText();
    }
    //end eventHandler
}
