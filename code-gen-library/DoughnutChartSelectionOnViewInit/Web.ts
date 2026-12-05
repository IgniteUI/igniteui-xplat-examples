//begin imports
import { IgcRingSeriesComponent } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class DoughnutChartSelectionOnViewInit {

    //begin eventHandler
    public doughnutChartSelectionOnViewInit(): void {
        // The sample opens with a slice already chosen, so the readout has something to say and the
        // selection styling is visible without the reader having to click first.
        var series = CodeGenHelper.findByName<IgcRingSeriesComponent>("ringSeries");
        series.selectedSlices.add(0);
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.dataSource as any[];
        var item = data != null && data.length > 0 ? data[0] : null;
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("SelectedSlice").primitiveValue = item == null ? "No Selection" : item.category;
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("SelectedSliceValue").primitiveValue = item == null ? "0%" : item.value + "%";
    }
    //end eventHandler
}
