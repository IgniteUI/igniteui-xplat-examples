//begin imports
import { IgcPropertyEditorPropertyDescriptionButtonClickEventArgs, IgcPropertyEditorPropertyDescriptionComponent } from 'igniteui-webcomponents-layouts';
import { IgcGeographicMapComponent, IgcAzureMapsImagery } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapAllImageryApplyAzureKey {

    //begin eventHandler
    public mapAllImageryApplyAzureKey(sender: any, args: IgcPropertyEditorPropertyDescriptionButtonClickEventArgs): void {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. An Azure style chosen before the key was entered gets it now; the other
        // sources need no key, and an Azure style chosen later reads the key row itself.
        var keyEditor = CodeGenHelper.findByName<IgcPropertyEditorPropertyDescriptionComponent>("AzureMapsKeyEditor");
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var azure = map.backgroundContent;
        if (azure instanceof IgcAzureMapsImagery) {
            azure.apiKey = ((keyEditor.primitiveValue as string) || "").trim();
        }
    }
    //end eventHandler
}
