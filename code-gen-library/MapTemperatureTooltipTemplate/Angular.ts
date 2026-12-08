import { Component, ViewChild, NgModule, TemplateRef } from '@angular/core';
import { BrowserModule } from "@angular/platform-browser";
import { BrowserAnimationsModule } from "@angular/platform-browser/animations";

//begin imports
//end imports

//begin template
@Component({
    template: `
<!-- begin content -->
    <ng-template let-item="item" #template>
        <!-- The isotherm point under the pointer: the temperature it carries and where it is, the
             coordinates as a map reader names them (hemisphere letters rather than signs). -->
        @if (item) {
        <div class="tooltipBox">
            <div class="tooltipRow">
                <div class="tooltipLbl">Temperature:</div>
                <div class="tooltipVal">{{ item.value.toFixed(1) }}°C</div>
            </div>
            <div class="tooltipRow">
                <div class="tooltipLbl">Latitude:</div>
                <div class="tooltipVal">{{ (item.lat >= 0 ? item.lat : -item.lat).toFixed(1) }}°{{ item.lat > 0 ? 'N' : 'S' }}</div>
            </div>
            <div class="tooltipRow">
                <div class="tooltipLbl">Longitude:</div>
                <div class="tooltipVal">{{ (item.lon >= 0 ? item.lon : -item.lon).toFixed(100 > (item.lon >= 0 ? item.lon : -item.lon) ? 1 : 0) }}{{ item.lon > 0 ? '°E' : '°W' }}</div>
            </div>
        </div>
        }
    </ng-template>
<!-- end content -->
    `,
    styles: [``]
})
export class MapTemperatureTooltipTemplateComponent {
    @ViewChild("template", { static: true })
    public template: TemplateRef<any>;

}

@NgModule({
    bootstrap: [],
    declarations: [
        MapTemperatureTooltipTemplateComponent
    ],
    imports: [
        BrowserModule,
        BrowserAnimationsModule
    ],
    providers: [],
    entryComponents: [],
    schemas: []
})
export class MapTemperatureTooltipTemplateModule {

}
//end template
