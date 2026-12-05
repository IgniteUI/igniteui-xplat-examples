//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcCategoryChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeToggleCategoryChartMarkers {
    //begin eventHandler
    public editorChangeToggleCategoryChartMarkers(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        // Checked shows a circle on every point; unchecked takes the markers away.
        const chart = CodeGenHelper.getDescription<IgcCategoryChartComponent>("content");
        const markers: any = args.newValue ? "Circle" : "None";
        chart.markerTypes = markers;
    }
    //end eventHandler
}
