//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeMapMarkerOutline {
    //begin eventHandler
    public editorChangeMapMarkerOutline(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var brush = args.newValue.toString();
        var series = map.actualSeries;
        for (var i = 0; i < series.length; i++) {
            (series[i] as any).markerOutline = brush;
        }
    }
    //end eventHandler
}
