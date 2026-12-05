//begin imports
import { IgcPropertyEditorPropertyDescriptionButtonClickEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

// Declared by the CategoryChartFrequency supporting item, which this item requires: in a
// generated sample that type is written beside the component, so there is no import of it there.
import { CategoryChartFrequency } from '../CategoryChartFrequency/Web';

export class EditorButtonToggleHighFrequency {

    //begin eventHandler
    public editorButtonToggleHighFrequency(sender: any, args: IgcPropertyEditorPropertyDescriptionButtonClickEventArgs): void {
        var frequency = CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.toggle();
        // The button names what it will do next.
        CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("ToggleUpdates").primitiveValue = frequency.runningText();
    }
    //end eventHandler
}
