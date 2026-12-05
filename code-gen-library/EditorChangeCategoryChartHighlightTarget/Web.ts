//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcCategoryChartComponent } from 'igniteui-webcomponents-charts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeCategoryChartHighlightTarget {
    //begin eventHandler
    public editorChangeCategoryChartHighlightTarget(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        const chart = CodeGenHelper.getDescription<IgcCategoryChartComponent>("content");
        const target = String(args.newValue);
        chart.isSeriesHighlightingEnabled = target == "Series";
        chart.isItemHighlightingEnabled = target == "Item";
        chart.isCategoryHighlightingEnabled = target == "Category";
    }
    //end eventHandler
}
