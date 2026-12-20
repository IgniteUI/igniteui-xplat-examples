//begin imports
using System;
using Android.Views;
using Infragistics.Portable.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Gauges;
//end imports

public class RadialGaugeSetSize
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void RadialGaugeSetSize(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var gauge = CodeGenHelper.GetDescription<RadialGaugeView>("content");
        if (gauge == null) return;
        var size = Convert.ToDouble(args.NewValue) * 5;
        // An Android View's Width/Height are its laid-out pixels, not settable: an explicit size is
        // a fixed LayoutParams dimension, in pixels, as the component renderer applies one.
        var density = gauge.Context == null ? 1.0 : gauge.Context.Resources.DisplayMetrics.Density;
        var px = (int)Math.Round(size * density);
        var layout = gauge.LayoutParameters ?? new ViewGroup.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent);
        layout.Width = px;
        layout.Height = px;
        gauge.LayoutParameters = layout;
        gauge.RequestLayout();
    }
    //end eventHandler
}
