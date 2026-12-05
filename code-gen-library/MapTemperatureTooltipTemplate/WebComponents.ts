//begin imports
import { html } from 'lit';
//end imports

export class MapTemperatureTooltipTemplate {
//begin template
//begin content
    public mapTemperatureTooltipTemplate = (context: any) => {
        const item = context.item;
        if (item == null) {
            return html``;
        }
        // The isotherm point under the pointer: the temperature it carries and where it is, the
        // coordinates as a map reader names them (hemisphere letters rather than signs).
        const latitude = (value: number) => Math.abs(value).toFixed(1) + "°" + (value > 0 ? "N" : "S");
        const longitude = (value: number) => {
            const magnitude = Math.abs(value);
            return (magnitude < 100 ? magnitude.toFixed(1) : magnitude.toFixed(0)) + (value > 0 ? "°E" : "°W");
        };
        return html`<div class="tooltipBox">
    <div class="tooltipRow">
        <div class="tooltipLbl">Temperature:</div>
        <div class="tooltipVal">${item.value.toFixed(1)}°C</div>
    </div>
    <div class="tooltipRow">
        <div class="tooltipLbl">Latitude:</div>
        <div class="tooltipVal">${latitude(item.lat)}</div>
    </div>
    <div class="tooltipRow">
        <div class="tooltipLbl">Longitude:</div>
        <div class="tooltipVal">${longitude(item.lon)}</div>
    </div>
</div>`;
    }
//end content
//end template
}
