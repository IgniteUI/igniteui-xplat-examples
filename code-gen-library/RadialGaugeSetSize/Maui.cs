//begin imports
using System;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Gauges;
//end imports

public class RadialGaugeSetSize
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void RadialGaugeSetSize(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var gauge = CodeGenHelper.GetDescription<XamRadialGauge>("content");
        if (gauge == null) return;
        var size = Convert.ToDouble(args.NewValue) * 5;
        // A MAUI view's Width/Height are its laid-out size; the size it asks for is the request.
        gauge.WidthRequest = size;
        gauge.HeightRequest = size;
    }
    //end eventHandler
}
