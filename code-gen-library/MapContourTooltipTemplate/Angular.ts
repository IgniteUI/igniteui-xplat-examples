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
        <!-- A contour line has no data item of its own: what the series hands the tooltip is the
             value the hovered line is drawn at, which here is a temperature. -->
        @if (item != null) {
        <div class="tooltipBox">
            <div class="tooltipRow">
                <div class="tooltipLbl">Temperature:</div>
                <div class="tooltipVal">{{ item.toFixed(1) }}°C</div>
            </div>
        </div>
        }
    </ng-template>
<!-- end content -->
    `,
    styles: [``]
})
export class MapContourTooltipTemplateComponent {
    @ViewChild("template", { static: true })
    public template: TemplateRef<any>;

}

@NgModule({
    bootstrap: [],
    declarations: [
        MapContourTooltipTemplateComponent
    ],
    imports: [
        BrowserModule,
        BrowserAnimationsModule
    ],
    providers: [],
    entryComponents: [],
    schemas: []
})
export class MapContourTooltipTemplateModule {

}
//end template
