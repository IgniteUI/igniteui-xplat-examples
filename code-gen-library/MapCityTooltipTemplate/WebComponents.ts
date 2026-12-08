//begin imports
import { html } from 'lit';
//end imports

export class MapCityTooltipTemplate {
//begin template
//begin content
    public mapCityTooltipTemplate = (context: any) => {
        const item = context.item;
        if (item == null) {
            return html``;
        }
        // The city under the pointer, with the population its bubble is sized and coloured by
        // (in millions) and where it is, the coordinates as a map reader names them.
        const latitude = (value: number) => Math.abs(value).toFixed(1) + "°" + (value > 0 ? "N" : "S");
        const longitude = (value: number) => {
            const magnitude = Math.abs(value);
            return (magnitude < 100 ? magnitude.toFixed(1) : magnitude.toFixed(0)) + (value > 0 ? "°E" : "°W");
        };
        return html`<div>
    <div class="tooltipTitle">${item.name}</div>
    <div class="tooltipBox">
        <div class="tooltipRow">
            <div class="tooltipLbl">Country:</div>
            <div class="tooltipVal">${item.country}</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Population:</div>
            <div class="tooltipVal">${item.population.toFixed(1)} M</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Latitude:</div>
            <div class="tooltipVal">${latitude(item.y)}</div>
        </div>
        <div class="tooltipRow">
            <div class="tooltipLbl">Longitude:</div>
            <div class="tooltipVal">${longitude(item.x)}</div>
        </div>
    </div>
</div>`;
    }
//end content
//end template
}
