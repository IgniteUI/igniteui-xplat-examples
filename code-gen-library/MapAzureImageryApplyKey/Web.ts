//begin imports
import { IgcPropertyEditorPropertyDescriptionButtonClickEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent, IgcGeographicTileSeriesComponent, IgcAzureMapsImagery } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapAzureImageryApplyKey {

    //begin eventHandler
    public mapAzureImageryApplyKey(sender: any, args: IgcPropertyEditorPropertyDescriptionButtonClickEventArgs): void {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. Azure asks both the base map and the overlay drawn over it for the key.
        const keyEditor = CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("AzureMapsKeyEditor");
        const key = ((keyEditor.primitiveValue as string) || "").trim();
        const map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        const series = CodeGenHelper.findByName<IgcGeographicTileSeriesComponent>("imagerySeries");

        (map.backgroundContent as IgcAzureMapsImagery).apiKey = key;
        (series.tileImagery as IgcAzureMapsImagery).apiKey = key;
    }
    //end eventHandler
}
