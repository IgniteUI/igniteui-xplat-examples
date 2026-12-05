//begin imports

//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

// Declared by the CategoryChartFrequency supporting item, which this item requires: in a
// generated sample that type is written beside the component, so there is no import of it there.
import { CategoryChartFrequency } from '../CategoryChartFrequency/Web';

export class CategoryChartHighFrequencyOnViewDestroy {

    //begin eventHandler
    public categoryChartHighFrequencyOnViewDestroy(): void {
        CodeGenHelper.getSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency").stop();
    }
    //end eventHandler
}
