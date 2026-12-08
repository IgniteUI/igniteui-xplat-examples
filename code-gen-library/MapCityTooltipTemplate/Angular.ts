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
        <!-- The city under the pointer, with the population its bubble is sized and coloured by
             (in millions) and where it is, the coordinates as a map reader names them. -->
        @if (item) {
        <div>
            <div class="tooltipTitle">{{ item.name }}</div>
            <div class="tooltipBox">
                <div class="tooltipRow">
                    <div class="tooltipLbl">Country:</div>
                    <div class="tooltipVal">{{ item.country }}</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Population:</div>
                    <div class="tooltipVal">{{ item.population.toFixed(1) }} M</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Latitude:</div>
                    <div class="tooltipVal">{{ (item.y >= 0 ? item.y : -item.y).toFixed(1) }}°{{ item.y > 0 ? 'N' : 'S' }}</div>
                </div>
                <div class="tooltipRow">
                    <div class="tooltipLbl">Longitude:</div>
                    <div class="tooltipVal">{{ (item.x >= 0 ? item.x : -item.x).toFixed(100 > (item.x >= 0 ? item.x : -item.x) ? 1 : 0) }}{{ item.x > 0 ? '°E' : '°W' }}</div>
                </div>
            </div>
        </div>
        }
    </ng-template>
<!-- end content -->
    `,
    styles: [``]
})
export class MapCityTooltipTemplateComponent {
    @ViewChild("template", { static: true })
    public template: TemplateRef<any>;

}

@NgModule({
    bootstrap: [],
    declarations: [
        MapCityTooltipTemplateComponent
    ],
    imports: [
        BrowserModule,
        BrowserAnimationsModule
    ],
    providers: [],
    entryComponents: [],
    schemas: []
})
export class MapCityTooltipTemplateModule {

}
//end template
