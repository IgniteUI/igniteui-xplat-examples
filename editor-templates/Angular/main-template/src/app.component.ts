import { AfterViewInit, Component, ViewChild, TemplateRef, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
//insert vmImports
//end vmImports
//insert descriptionImports
//end descriptionImports
//insert vmLibraryImports
//end vmLibraryImports
//insert handlersImports
//end handlersImports
//insert templateImports
//end templateImports
//insert supportingImports
//end supportingImports
//insert bindingImports
//end bindingImports

//ifdef editor
import { defineAllComponents } from 'igniteui-webcomponents';
//endifdef editor

//ifdef editor
defineAllComponents();
//endifdef editor

//insert supportingTypes
//end supportingTypes

@Component({
    standalone: false,
    selector: "app-root",
    styleUrls: ["./app.component.scss"],
    templateUrl: "./app.component.html",
    changeDetection: ChangeDetectionStrategy.OnPush
})


export class AppComponent implements AfterViewInit
{	
		
	//insert bindingFields
    //end bindingFields
    //insert vmProperties
    //end vmProperties
    //insert descriptionRegister
    //end descriptionRegister
		
	public constructor(private _detector: ChangeDetectorRef) 
	{
		//insert onInit
		//end onInit
	}
	
	public ngAfterViewInit(): void
	{
//ifdef contentCode
		//insert contentCode
		//end contentCode
//endifdef contentCode
		//insert bindingCode
		//end bindingCode

		//insert onViewInit
		//end onViewInit
	}
//ifdef onViewDestroy

	// What onViewInit started stops when the component is destroyed.
	public ngOnDestroy(): void
	{
		//insert onViewDestroy
		//end onViewDestroy
	}
//endifdef onViewDestroy
	
	//insert eventHandlers
    //end eventHandlers
	//insert templateSupportingMethods
    //end templateSupportingMethods

}

