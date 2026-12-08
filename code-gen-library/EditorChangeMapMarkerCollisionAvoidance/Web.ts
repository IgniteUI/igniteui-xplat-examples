//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent, IgcGeographicSymbolSeriesComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeMapMarkerCollisionAvoidance {
    //begin eventHandler
    public editorChangeMapMarkerCollisionAvoidance(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var collisionAvoidance = args.newValue;
        var series = map.actualSeries;
        for (var i = 0; i < series.length; i++) {
            if (series[i] instanceof IgcGeographicSymbolSeriesComponent) {
                (series[i] as any).markerCollisionAvoidance = collisionAvoidance;
            }
        }
    }
    //end eventHandler
}
