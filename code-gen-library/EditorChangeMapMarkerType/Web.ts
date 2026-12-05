//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeMapMarkerType {
    //begin eventHandler
    public editorChangeMapMarkerType(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var markerTypeVal = args.newValue;
        var series = map.actualSeries;
        for (var i = 0; i < series.length; i++) {
            (series[i] as any).markerType = markerTypeVal;
        }
    }
    //end eventHandler
}
