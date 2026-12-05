//begin imports
import { IgrGeographicPolylineSeries, IgrGeographicSymbolSeries } from 'igniteui-react-maps';
import { IChartTooltipProps } from 'igniteui-react-core';
//end imports

import { CodeGenHelper } from 'igniteui-react-core';

export class MapBindingMultipleSourcesTooltipsOnViewInit {

    //begin eventHandler
    /** Each of the map's three data sources gets a tooltip that tells what its shapes stand for. */
    public mapBindingMultipleSourcesTooltipsOnViewInit(): void {
        // a flight: the two cities it connects, how far apart they are, how long it takes and how many fly it
        var lineSeries = CodeGenHelper.findByName<IgrGeographicPolylineSeries>("lineSeries");
        lineSeries.tooltipTemplate = (context: IChartTooltipProps) => {
            var flight = context.dataContext.item;
            if (flight == null) {
                return null;
            }
            return <div>
                <div className="tooltipTitle" style={{ color: "rgb(151, 7, 7)" }}>{flight.origin.name} - {flight.dest.name}</div>
                <div className="tooltipBox">
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Distance:</div>
                        <div className="tooltipVal">{flight.distance.toFixed(0)} km</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Duration:</div>
                        <div className="tooltipVal">{flight.time.toFixed(1)} h</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Passengers:</div>
                        <div className="tooltipVal">{flight.passengers}</div>
                    </div>
                </div>
            </div>;
        };

        // a meridian or a parallel: which one it is
        var gridSeries = CodeGenHelper.findByName<IgrGeographicPolylineSeries>("gridSeries");
        gridSeries.tooltipTemplate = (context: IChartTooltipProps) => {
            var gridline = context.dataContext.item;
            if (gridline == null) {
                return null;
            }
            return <div>
                <div style={{ fontWeight: 700 }}>{Math.abs(gridline.degree).toFixed(1) + "°" + gridline.direction}</div>
            </div>;
        };

        // an airport: the city, its country, how many people live there and how many flights land there
        var symbolSeries = CodeGenHelper.findByName<IgrGeographicSymbolSeries>("symbolSeries");
        symbolSeries.tooltipTemplate = (context: IChartTooltipProps) => {
            var airport = context.dataContext.item;
            if (airport == null) {
                return null;
            }
            return <div>
                <div className="tooltipTitle">City: {airport.name}</div>
                <div className="tooltipBox">
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Country:</div>
                        <div className="tooltipVal">{airport.country}</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Population:</div>
                        <div className="tooltipVal">{airport.pop.toFixed(1)} M</div>
                    </div>
                    <div className="tooltipRow">
                        <div className="tooltipLbl">Flights:</div>
                        <div className="tooltipVal">{airport.flights}</div>
                    </div>
                </div>
            </div>;
        };
    }
    //end eventHandler
}
