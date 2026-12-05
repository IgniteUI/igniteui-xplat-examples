//begin imports
import { IgcPropertyEditorPropertyDescriptionChangedEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
import { IgcArcGISOnlineMapImagery, IgcOpenStreetMapImagery, IgcAzureMapsImagery, AzureMapsImageryStyle } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class EditorChangeImagerySource {

    //begin eventHandler
    public editorChangeImagerySource(sender: any, args: IgcPropertyEditorPropertyDescriptionChangedEventArgs): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var name = args.newValue.toString();
        if (name === "OpenStreetMaps") {
            map.backgroundContent = new IgcOpenStreetMapImagery();
        } else if (name.indexOf("AzureMaps ") === 0) {
            // Azure serves nothing without a key: the one typed into the key row, if any, goes with the
            // style. Traffic is street-level, so it opens on New York City; the rest on the United States.
            var style = name.substring("AzureMaps ".length);
            var keyEditor = CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("AzureMapsKeyEditor");
            var azure = new IgcAzureMapsImagery();
            azure.apiKey = ((keyEditor.primitiveValue as string) || "").trim();
            azure.imageryStyle = AzureMapsImageryStyle[style as keyof typeof AzureMapsImageryStyle];
            map.backgroundContent = azure;
            if (style.indexOf("Traffic") === 0) {
                map.zoomToGeographic({ left: -74.2591, top: 40.4774, width: 0.5587, height: 0.4402 });
            } else {
                map.zoomToGeographic({ left: -134.5, top: 16.0, width: 70.0, height: 37.0 });
            }
        } else {
            var imagery = new IgcArcGISOnlineMapImagery();
            imagery.mapServerUri = name;
            map.backgroundContent = imagery;
        }
    }
    //end eventHandler
}
