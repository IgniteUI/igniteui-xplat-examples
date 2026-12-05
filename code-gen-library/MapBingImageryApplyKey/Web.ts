//begin imports
import { IgcPropertyEditorPropertyDescriptionButtonClickEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent, IgcBingMapsMapImagery } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapBingImageryApplyKey {

    //begin eventHandler
    public mapBingImageryApplyKey(sender: any, args: IgcPropertyEditorPropertyDescriptionButtonClickEventArgs): void {
        // The key row only holds what is typed: applying it on every keystroke would send metadata
        // requests with partial keys. Both maps show Bing imagery, so both are given the key.
        const keyEditor = CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("BingMapsKeyEditor");
        const key = ((keyEditor.primitiveValue as string) || "").trim();
        const aerialMap = CodeGenHelper.getDescription<IgcGeographicMapComponent>("aboveContent");
        const roadMap = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");

        (aerialMap.backgroundContent as IgcBingMapsMapImagery).apiKey = key;
        (roadMap.backgroundContent as IgcBingMapsMapImagery).apiKey = key;
    }
    //end eventHandler
}
