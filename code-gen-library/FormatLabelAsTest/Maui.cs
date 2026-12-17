//begin imports
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class FormatLabelAsTest
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.AxisFormatLabelEventHandler
    public void FormatLabelAsTest(object sender, AxisFormatLabelEventArgs args)
    {
        args.Label = "TEST";
    }
    //end eventHandler
}
