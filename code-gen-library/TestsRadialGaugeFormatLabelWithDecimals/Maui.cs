//begin imports
using Infragistics.Maui.Controls.Gauges;
//end imports

public class TestsRadialGaugeFormatLabelWithDecimals
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Gauges.FormatRadialGaugeLabelHandler
    public void TestsRadialGaugeFormatLabelWithDecimals(object sender, FormatRadialGaugeLabelEventArgs args)
    {									
		
		args.Label = args.Value.ToString("F3"); 
			
    }
    //end eventHandler
}