// Component, TemplateRef and ViewChild are imported by every generated Angular component already.
import { Component, TemplateRef, ViewChild } from '@angular/core';
// Declared by the MapGeodesics supporting item, which MapBindingDataModelOnViewInit requires beside this one.
import { MapGeodesics } from '../MapGeodesics/Web';
import { CodeGenHelper } from 'igniteui-angular-core';

//begin imports
//end imports

//begin supportingTypes
/** The templates of the tooltips of the flights' routes and cities. */
@Component({
    standalone: true,
    selector: "map-binding-data-model-tooltips",
    template: `
    <!-- the route's two cities, how far apart they are and how long the flight takes -->
    <ng-template let-item="item" #routeTooltip>
        @if (item) {
        <div>
            <div class="tooltipTitle">{{item.origin.name}} - {{item.dest.name}}</div>
            <div class="tooltipBox">
                <div class="tooltipRow">
                    <div class="tooltipLbl">Distance:</div>
                    <div class="tooltipVal">{{item.distance.toFixed(0)}} km</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Duration:</div>
                    <div class="tooltipVal">{{item.time.toFixed(1)}} h</div>
                </div>
            </div>
        </div>
        }
    </ng-template>
    <!-- the city under a title in its flight's colour, with its country and where it is -->
    <ng-template let-item="item" let-series="series" #cityTooltip>
        @if (item && series) {
        <div>
            <div class="tooltipTitle" [style.color]="series.markerOutline">{{item.name}}</div>
            <div class="tooltipBox">
                <div class="tooltipRow">
                    <div class="tooltipLbl">Country:</div>
                    <div class="tooltipVal">{{item.country}}</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Latitude:</div>
                    <div class="tooltipVal">{{geodesics.toStringLat(item.lat)}}</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Longitude:</div>
                    <div class="tooltipVal">{{geodesics.toStringLon(item.lon)}}</div>
                </div>
            </div>
        </div>
        }
    </ng-template>
    `
})
export class MapBindingDataModelTooltipsComponent {
    @ViewChild("routeTooltip", { static: true })
    public routeTooltip: TemplateRef<any>;
    @ViewChild("cityTooltip", { static: true })
    public cityTooltip: TemplateRef<any>;
    /** formats the latitude and longitude of a city */
    public geodesics: MapGeodesics = CodeGenHelper.getSharedSupporting<MapGeodesics>("MapGeodesics");
}
//end supportingTypes
