//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleSummaryColumns1
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleColumnHandler
    public void TestsDataLegendStyleSummaryColumns1(object sender, DataLegendStylingColumnEventArgs args)
    {         
        args.ValueTextColor = new SolidColorBrush(Colors.Red);
    }
    //end eventHandler
}