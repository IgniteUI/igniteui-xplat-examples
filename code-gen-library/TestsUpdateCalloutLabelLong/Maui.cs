//begin imports
using System;
using System.Collections;
using System.Collections.Generic;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsUpdateCalloutLabelLong
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.CalloutLabelUpdatingEventHandler
    public void TestsUpdateCalloutLabelLong(object sender, CalloutLabelUpdatingEventArgs args)
    {
        args.Label = args.Label + " EXTENDED BY THE LABEL UPDATING EVENT";
    }
    //end eventHandler
}
