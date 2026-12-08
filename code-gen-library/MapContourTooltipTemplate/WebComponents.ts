//begin imports
import { html } from 'lit';
//end imports

export class MapContourTooltipTemplate {
//begin template
//begin content
    public mapContourTooltipTemplate = (context: any) => {
        // A contour line has no data item of its own: what the series hands the tooltip is the
        // value the hovered line is drawn at, which here is a temperature.
        const value = context.item;
        if (value == null) {
            return html``;
        }
        return html`<div class="tooltipBox">
    <div class="tooltipRow">
        <div class="tooltipLbl">Temperature:</div>
        <div class="tooltipVal">${value.toFixed(1)}°C</div>
    </div>
</div>`;
    }
//end content
//end template
}
