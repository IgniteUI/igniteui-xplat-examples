//begin imports
import { IgxPropertyEditorPropertyDescriptionChangedEventArgs, IgxPropertyEditorPropertyDescriptionComponent } from 'igniteui-angular-layouts';
import { IgxGeographicMapComponent, IgxGeographicMapImagery, IgxArcGISOnlineMapImagery, IgxOpenStreetMapImagery, IgxAzureMapsImagery, AzureMapsImageryStyle } from 'igniteui-angular-maps';
//end imports

import { CodeGenHelper } from 'igniteui-angular-core';

export class MapOfflineImagerySourceChanged {
    //begin eventHandler
    public mapOfflineImagerySourceChanged(sender: any, args: IgxPropertyEditorPropertyDescriptionChangedEventArgs): void {
        const map = CodeGenHelper.getDescription<IgxGeographicMapComponent>("content");
        const response = CodeGenHelper.findByName<any>("MapOfflineImageryResponse");
        if (typeof response !== "function") throw new Error("The sidecar's offline imagery response handler is not bound.");
        const source = args.newValue.toString();
        const isAzure = source.indexOf("AzureMaps ") === 0;
        const imagery: IgxGeographicMapImagery = source === "OpenStreetMaps"
            ? new IgxOpenStreetMapImagery() : isAzure ? new IgxAzureMapsImagery() : new IgxArcGISOnlineMapImagery();
        imagery.isDryRun = true;
        imagery.dryRunRequest.subscribe(event => response(event.sender, event.args));
        if (imagery instanceof IgxArcGISOnlineMapImagery) imagery.mapServerUri = source;
        if (imagery instanceof IgxAzureMapsImagery) {
            const style = source.substring("AzureMaps ".length);
            const keyEditor = CodeGenHelper.findByName<IgxPropertyEditorPropertyDescriptionComponent>("AzureMapsKeyEditor");
            imagery.apiKey = ((keyEditor.primitiveValue as string) || "").trim();
            imagery.imageryStyle = AzureMapsImageryStyle[style as keyof typeof AzureMapsImageryStyle];
        }
        map.backgroundContent = imagery;
        if (isAzure) {
            if (source.indexOf("AzureMaps Traffic") === 0) {
                map.zoomToGeographic({ left: -74.2591, top: 40.4774, width: 0.5587, height: 0.4402 });
            } else {
                map.zoomToGeographic({ left: -134.5, top: 16.0, width: 70.0, height: 37.0 });
            }
        }
    }
    //end eventHandler
}
