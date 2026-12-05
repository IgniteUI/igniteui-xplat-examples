//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent, IgcAzureMapsImagery, AzureMapsImageryStyle } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapAzureImageryStyleChanged {

    //begin eventHandler
    public mapAzureImageryStyleChanged(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        // The row sets the overlay's style itself; what goes under it and where to look depend on
        // the style. Traffic and weather read best over dark grey, everything else over satellite.
        // Traffic is street-level, so it opens on New York City; the rest open on the United States.
        const style = args.newValue.toString();
        const isTraffic = style.indexOf("Traffic") === 0;
        const isWeather = style.indexOf("Weather") === 0;
        const map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");

        const background = map.backgroundContent as IgcAzureMapsImagery;
        background.imageryStyle = isTraffic || isWeather ? AzureMapsImageryStyle.DarkGrey : AzureMapsImageryStyle.Satellite;

        if (isTraffic) {
            map.zoomToGeographic({ left: -74.2591, top: 40.4774, width: 0.5587, height: 0.4402 });
        } else {
            map.zoomToGeographic({ left: -134.5, top: 16.0, width: 70.0, height: 37.0 });
        }
    }
    //end eventHandler
}
