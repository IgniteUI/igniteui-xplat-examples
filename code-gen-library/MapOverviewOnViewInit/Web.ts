//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapOverviewOnViewInit {

    //begin eventHandler
    /**
     * The map opens on most of the inhabited world rather than on all of it, as fractions of the world's
     * width and height. It is the view's initial state, so it is set once when the view is ready, and a
     * re-render cannot put it back over the user's zoom.
     */
    public mapOverviewOnViewInit(): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        map.updateZoomWindow({ left: 0.2, top: 0.1, width: 0.7, height: 0.7 });
    }
    //end eventHandler
}
