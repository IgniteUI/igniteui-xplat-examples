using System.ComponentModel;
using Infragistics.Maui;
// The Infragistics brushes and collections the components take, which MAUI's controls namespace also
// names: a sample whose items import that namespace (for a DataTemplate, a Label) means these.
using Brush = Infragistics.Maui.Brush;
using SolidColorBrush = Infragistics.Maui.SolidColorBrush;
using LinearGradientBrush = Infragistics.Maui.LinearGradientBrush;
using GradientStop = Infragistics.Maui.GradientStop;
using GradientStopCollection = Infragistics.Maui.GradientStopCollection;
using DoubleCollection = Infragistics.Maui.DoubleCollection;

//insert vmImports
//end vmImports
//insert modulesImports
//end modulesImports
//insert descriptionImports
//end descriptionImports
//insert bindingImports
//end bindingImports
//insert vmLibraryImports
//end vmLibraryImports
//insert handlersImports
//end handlersImports
//insert templateImports
//end templateImports
//insert supportingImports
//end supportingImports

namespace Sample;

public partial class Sample : Microsoft.Maui.Controls.ContentView
{
    //insert bindingFields
    //end bindingFields

    // The sample's templates: MAUI's library templates are DataTemplates built in code.
    //insert templateContents
    //end templateContents

    public Sample()
    {
        //insert bindingInit
        //end bindingInit

        this.InitializeComponent();

        BindingContext = this;

        this.Loaded += (s, e) => {
//ifdef bindingCode
            //insert bindingCode
            //end bindingCode
//endifdef bindingCode
//ifdef contentCode
            //insert contentCode
            //end contentCode
            this.ContentRoot.Children.Add($$contentRootName);
//endifdef contentCode

//ifdef onInit
            //insert onInit
            //end onInit
//endifdef onInit

//ifdef onViewInit
            //insert onViewInit
            //end onViewInit
//endifdef onViewInit
        };
//ifdef onViewDestroy

        // What onViewInit started stops when the sample leaves the visual tree.
        this.Unloaded += (s, e) => {
            //insert onViewDestroy
            //end onViewDestroy
        };
//endifdef onViewDestroy
    }

    //insert vmProperties
    //end vmProperties

    //insert descriptionRegister
    //end descriptionRegister

    //insert eventHandlers
    //end eventHandlers
    //insert templateSupportingMethods
    //end templateSupportingMethods
}

//insert supportingTypes
//end supportingTypes
