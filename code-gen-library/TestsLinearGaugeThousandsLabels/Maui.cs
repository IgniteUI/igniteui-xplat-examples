//begin imports
using Infragistics.Maui.Controls.Gauges;
//end imports

public class TestsLinearGaugeThousandsLabels
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Gauges.FormatLinearGraphLabelHandler
    public void TestsLinearGaugeThousandsLabels(object sender, FormatLinearGraphLabelEventArgs args)
    {		
		var val = args.Value;
		if (args.Value > 1000)
			val = args.Value / 1000;
		args.Label = "$" + val.ToString() + " K";
			
    }
    //end eventHandler
}