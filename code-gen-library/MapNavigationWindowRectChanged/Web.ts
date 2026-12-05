//begin imports
import { IgcRectChangedEventArgs } from 'igniteui-webcomponents-core';
import { IgcGeographicMapComponent } from 'igniteui-webcomponents-maps';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapNavigationWindowRectChanged {

    //begin eventHandler
    /**
     * Each time the map's window moves, the panel reports where it now is: the geographic region it
     * shows, the window itself as fractions of the world, and the window's position and scale. The
     * window rect is the event's new value; the position is its top-left corner and the map's scale is
     * the smaller of its width and height, which is what the map's actual window properties hold.
     */
    public mapNavigationWindowRectChanged(sender: any, args: IgcRectChangedEventArgs): void {
        var map = CodeGenHelper.getDescription<IgcGeographicMapComponent>("content");
        var windowRect = args.newRect;
        var geoRect = map.getGeographicFromZoom(windowRect);

        CodeGenHelper.findByName<any>("geographicRect").primitiveValue =
            "T: " + this.mapNavigationToLatitude(geoRect.top) +
            "  L: " + this.mapNavigationToLongitude(geoRect.left) +
            "  H: " + this.mapNavigationToLongitude(geoRect.height) +
            "  W: " + this.mapNavigationToLongitude(geoRect.width);
        CodeGenHelper.findByName<any>("windowRect").primitiveValue =
            "T: " + windowRect.top.toFixed(4) +
            "  L: " + windowRect.left.toFixed(4) +
            "  H: " + windowRect.height.toFixed(4) +
            "  W: " + windowRect.width.toFixed(4);
        CodeGenHelper.findByName<any>("windowPosition").primitiveValue =
            "Horizontal: " + windowRect.left.toFixed(4) +
            "  Vertical: " + windowRect.top.toFixed(4) +
            "  Scale: " + Math.min(windowRect.width, windowRect.height).toFixed(4);
    }

    public mapNavigationToLongitude(value: number): string {
        var clamped = Math.min(180, Math.max(-180, value));
        return Math.abs(clamped).toFixed(1) + (clamped > 0 ? "°E" : "°W");
    }

    public mapNavigationToLatitude(value: number): string {
        var clamped = Math.min(90, Math.max(-90, value));
        return Math.abs(clamped).toFixed(1) + (clamped > 0 ? "°N" : "°S");
    }
    //end eventHandler
}
