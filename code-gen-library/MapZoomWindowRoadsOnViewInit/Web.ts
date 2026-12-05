//begin imports
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapZoomWindowRoadsOnViewInit {

    //begin eventHandler
    /**
     * The map opens on the roads of central and eastern North America rather than on the whole world: the
     * window is the part of the world shown, as fractions of its width and height. It is the view's initial state,
     * so it is set once when the view is ready, and a re-render cannot put it back over the user's zoom.
     */
    public mapZoomWindowRoadsOnViewInit(): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        map.updateZoomWindow({ left: 0.195, top: 0.325, width: 0.2, height: 0.1 });
    }
    //end eventHandler
}
