//begin imports
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class FormatLabelAsLongLongTest
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.AxisFormatLabelEventHandler
    public void FormatLabelAsLongLongTest(object sender, AxisFormatLabelEventArgs args)
    {
        args.Label = "LONGLONGTEST";
    }
    //end eventHandler
}
