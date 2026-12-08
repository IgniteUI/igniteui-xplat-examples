// Component, TemplateRef and ViewChild are imported by every generated Angular component already.
import { Component, TemplateRef, ViewChild } from '@angular/core';

//begin imports
//end imports

//begin supportingTypes
/** The templates of the tooltips of the flights, the gridlines and the airports. */
@Component({
    standalone: true,
    selector: "map-binding-multiple-sources-tooltips",
    template: `
    <!-- a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it -->
    <ng-template let-item="item" #flightTooltip>
        @if (item) {
        <div>
            <div class="tooltipTitle" style="color: rgb(151, 7, 7)">{{item.origin.name}} - {{item.dest.name}}</div>
            <div class="tooltipBox">
                <div class="tooltipRow">
                    <div class="tooltipLbl">Distance:</div>
                    <div class="tooltipVal">{{item.distance.toFixed(0)}} km</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Duration:</div>
                    <div class="tooltipVal">{{item.time.toFixed(1)}} h</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Passengers:</div>
                    <div class="tooltipVal">{{item.passengers}}</div>
                </div>
            </div>
        </div>
        }
    </ng-template>
    <!-- a meridian or a parallel: which one it is -->
    <ng-template let-item="item" #gridlineTooltip>
        @if (item) {
        <div>
            <div style="font-weight: 700">{{abs(item.degree).toFixed(1)}}°{{item.direction}}</div>
        </div>
        }
    </ng-template>
    <!-- an airport: the city, its country, how many people live there and how many flights land there -->
    <ng-template let-item="item" #airportTooltip>
        @if (item) {
        <div>
            <div class="tooltipTitle">City: {{item.name}}</div>
            <div class="tooltipBox">
                <div class="tooltipRow">
                    <div class="tooltipLbl">Country:</div>
                    <div class="tooltipVal">{{item.country}}</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Population:</div>
                    <div class="tooltipVal">{{item.pop.toFixed(1)}} M</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Flights:</div>
                    <div class="tooltipVal">{{item.flights}}</div>
                </div>
            </div>
        </div>
        }
    </ng-template>
    `
})
export class MapBindingMultipleSourcesTooltipsComponent {
    @ViewChild("flightTooltip", { static: true })
    public flightTooltip: TemplateRef<any>;
    @ViewChild("gridlineTooltip", { static: true })
    public gridlineTooltip: TemplateRef<any>;
    @ViewChild("airportTooltip", { static: true })
    public airportTooltip: TemplateRef<any>;

    /** Angular templates cannot reach Math, so the gridline's degrees are made positive here. */
    public abs(value: number): number {
        return Math.abs(value);
    }
}
//end supportingTypes
