//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapDisplayOsmImageryOnViewInit {

    //begin eventHandler
    /**
     * The map opens on the whole inhabited world, from the Pacific to Japan and from Antarctica to the
     * Arctic, without the empty polar margins. It is the view's initial state, so it is set once when the
     * view is ready, and a re-render cannot put it back over the user's zoom.
     */
    public mapDisplayOsmImageryOnViewInit(): void {
        var region = { left: -150.0, top: -60.0, width: 315.0, height: 140.0 };
        CodeGenHelper.getDescription<IgcGeographicMapComponent>("content").zoomToGeographic(region);
    }
    //end eventHandler
}
