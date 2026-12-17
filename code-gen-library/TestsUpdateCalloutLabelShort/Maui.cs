//begin imports
using System;
using System.Collections;
using System.Collections.Generic;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsUpdateCalloutLabelShort
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.CalloutLabelUpdatingEventHandler
    public void TestsUpdateCalloutLabelShort(object sender, CalloutLabelUpdatingEventArgs args)
    {
        args.Label = "X";
    }
    //end eventHandler
}
