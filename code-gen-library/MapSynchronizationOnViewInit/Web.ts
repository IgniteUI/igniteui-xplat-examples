//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapSynchronizationOnViewInit {

    //begin eventHandler
    /**
     * Both maps open on Europe. They follow each other's window once the user moves either; their initial
     * window is the views' state, so it is set once when they are ready, and a re-render cannot put it back
     * over the user's zoom.
     */
    public mapSynchronizationOnViewInit(): void {
        var region = { left: -36.0, top: 31.0, width: 98.0, height: 38.0 };
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("content").zoomToGeographic(region);
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("contentBottom").zoomToGeographic(region);
    }
    //end eventHandler
}
