//begin imports
import { IgcGeographicPolylineSeriesComponent, IgcGeographicSymbolSeriesComponent } from 'igniteui-webcomponents-maps';
import { html } from 'lit';
//end imports

import { CodeGenHelper } from 'igniteui-webcomponents-core';

export class MapBindingMultipleSourcesTooltipsOnViewInit {

    //begin eventHandler
    /** Each of the map's three data sources gets a tooltip that tells what its shapes stand for. */
    public mapBindingMultipleSourcesTooltipsOnViewInit(): void {
        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.findByName<IgcGeographicPolylineSeriesComponent>("lineSeries");
        lineSeries.tooltipTemplate = (context: any) => {
            var flight = context.item;
            if (flight == null) {
                return html``;
            }
            return html`<div>
    <div class="tooltipTitle" style="color: rgb(151, 7, 7)">${flight.origin.name} - ${flight.dest.name}</div>
    <div class="tooltipBox">
        <div class="tooltipRow">
            <div class="tooltipLbl">Distance:</div>
            <div class="tooltipVal">${flight.distance.toFixed(0)} km</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Duration:</div>
            <div class="tooltipVal">${flight.time.toFixed(1)} h</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Passengers:</div>
            <div class="tooltipVal">${flight.passengers}</div>
        </div>
    </div>
</div>`;
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.findByName<IgcGeographicPolylineSeriesComponent>("gridSeries");
        gridSeries.tooltipTemplate = (context: any) => {
            var gridline = context.item;
            if (gridline == null) {
                return html``;
            }
            return html`<div>
    <div style="font-weight: 700">${Math.abs(gridline.degree).toFixed(1)}°${gridline.direction}</div>
</div>`;
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.findByName<IgcGeographicSymbolSeriesComponent>("symbolSeries");
        symbolSeries.tooltipTemplate = (context: any) => {
            var airport = context.item;
            if (airport == null) {
                return html``;
            }
            return html`<div>
    <div class="tooltipTitle">City: ${airport.name}</div>
    <div class="tooltipBox">
        <div class="tooltipRow">
            <div class="tooltipLbl">Country:</div>
            <div class="tooltipVal">${airport.country}</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Population:</div>
            <div class="tooltipVal">${airport.pop.toFixed(1)} M</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Flights:</div>
            <div class="tooltipVal">${airport.flights}</div>
        </div>
    </div>
</div>`;
        };
    }
    //end eventHandler
}
