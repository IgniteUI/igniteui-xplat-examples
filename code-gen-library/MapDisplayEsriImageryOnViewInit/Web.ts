//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapDisplayEsriImageryOnViewInit {

    //begin eventHandler
    /**
     * The three maps open on the same region, the Caribbean, so their imagery can be compared side by side.
     * It is the views' initial state, so it is set once when they are ready, and a re-render cannot put it
     * back over the user's zoom.
     */
    public mapDisplayEsriImageryOnViewInit(): void {
        var region = { left: -92.9, top: 5.4, width: 35.1, height: 25.8 };
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("leftContent").zoomToGeographic(region);
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("content").zoomToGeographic(region);
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("rightContent").zoomToGeographic(region);
    }
    //end eventHandler
}
