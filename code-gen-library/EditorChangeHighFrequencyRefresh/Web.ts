//begin imports
import { IgcCategoryChartComponent } from 'igniteui-webcomponents-charts';
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

// Declared by the CategoryChartFrequency supporting item, which this item requires: in a
// generated sample that type is written beside the component, so there is no import of it there.
import { CategoryChartFrequency } from '../CategoryChartFrequency/Web';

export class EditorChangeHighFrequencyRefresh {

    //begin eventHandler
    public editorChangeHighFrequencyRefresh(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.refreshMilliseconds = Number(args.newValue);
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("RefreshInfo").primitiveValue = frequency.refreshText();
        frequency.restartTimer(CodeGenHelper.getDescription<IgcCategoryChartComponent>("content"));
    }
    //end eventHandler
}
