//begin imports
using System;
using CoreGraphics;
using UIKit;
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
        // A UIView has no Width/Height to set: an explicit size is its frame, as the component
        // renderer applies one, with the fill-the-container autoresizing dropped so the size holds.
        var frame = gauge.Frame;
        gauge.AutoresizingMask &= ~(UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight);
        frame.Size = new CGSize(size, size);
        gauge.Frame = frame;
        gauge.SetNeedsLayout();
        gauge.Superview?.SetNeedsLayout();
    }
    //end eventHandler
}
