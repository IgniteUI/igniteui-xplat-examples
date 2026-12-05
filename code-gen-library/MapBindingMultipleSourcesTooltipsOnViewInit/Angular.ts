//begin imports
import { IgxGeographicMapComponent, IgxGeographicPolylineSeriesComponent, IgxGeographicSymbolSeriesComponent } from 'igniteui-angular-maps';
//end imports

import { CodeGenHelper } from 'igniteui-angular-core';
// Declared by the MapBindingMultipleSourcesTooltips supporting item, which this item requires: in a generated
// sample it is written beside the component, so there is no import of it there.
import { MapBindingMultipleSourcesTooltipsComponent } from '../MapBindingMultipleSourcesTooltips/Angular';

export class MapBindingMultipleSourcesTooltipsOnViewInit {

    //begin eventHandler
    /** Each of the map's three data sources gets a tooltip that tells what its shapes stand for. */
    public mapBindingMultipleSourcesTooltipsOnViewInit(): void {
        // An Angular series takes its tooltip as a TemplateRef. The templates come from a component made in
        // code, in the map's own container for dynamic content, where the map makes the component holding
        // its default tooltips the same way.
        var geoMap = CodeGenHelper.getDescription<IgxGeographicMapComponent>("content");
        var tooltips = geoMap._dynamicContent.createComponent(MapBindingMultipleSourcesTooltipsComponent).instance;

        var lineSeries = CodeGenHelper.findByName<IgxGeographicPolylineSeriesComponent>("lineSeries");
        lineSeries.tooltipTemplate = tooltips.flightTooltip;
        var gridSeries = CodeGenHelper.findByName<IgxGeographicPolylineSeriesComponent>("gridSeries");
        gridSeries.tooltipTemplate = tooltips.gridlineTooltip;
        var symbolSeries = CodeGenHelper.findByName<IgxGeographicSymbolSeriesComponent>("symbolSeries");
        symbolSeries.tooltipTemplate = tooltips.airportTooltip;
    }
    //end eventHandler
}
