//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

// Declared by the CategoryChartFrequency supporting item, which this item requires: in a
// generated sample that type is written beside the component, so there is no import of it there.
import { CategoryChartFrequency } from '../CategoryChartFrequency/Web';

export class EditorChangeHighFrequencyPoints {

    //begin eventHandler
    public editorChangeHighFrequencyPoints(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.points = Number(args.newValue);
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("DataPointsInfo").primitiveValue = frequency.pointsText();
    }
    //end eventHandler
}
