//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapZoomWindowOnViewInit {

    //begin eventHandler
    /**
     * The map opens on the populated middle of the world rather than on all of it: the window is the
     * part of the world shown, as fractions of its width and height. It is the view's initial state,
     * so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
     */
    public mapZoomWindowOnViewInit(): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        map.updateZoomWindow({ left: 0.2, top: 0.1, width: 0.6, height: 0.6 });
    }
    //end eventHandler
}
