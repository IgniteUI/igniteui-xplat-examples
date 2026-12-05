//begin imports
import { IgcSliceClickEventArgs, IgcDoughnutChartComponent, IgcRingSeriesComponent } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class DoughnutChartSelectionSliceClick {

    //begin eventHandler
    public doughnutChartSelectionSliceClick(sender: any, args: IgcSliceClickEventArgs): void {
        // A click that selects reports which slice; a click that clears the selection reports that.
        // The ring series is taken off its doughnut chart rather than looked up by its own name: a
        // series nested in the chart has no reference of its own on every platform.
        var chart = CodeGenHelper.getDescription<IgcDoughnutChartComponent>("content");
        var series = chart.actualSeries[0] as IgcRingSeriesComponent;
        var index = args.isSelected ? args.index : -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.dataSource as any[];
        var item = index >= 0 && data != null && index < data.length ? data[index] : null;
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("SelectedSlice").primitiveValue = item == null ? "No Selection" : item.category;
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("SelectedSliceValue").primitiveValue = item == null ? "0%" : item.value + "%";
    }
    //end eventHandler
}
