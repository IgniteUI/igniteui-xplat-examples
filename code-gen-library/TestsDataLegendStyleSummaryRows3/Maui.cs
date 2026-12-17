//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleSummaryRows3
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleSummaryRows3(object sender, DataLegendStylingRowEventArgs args)
    {															
		 args.TitleText = "TOTAL";
		 args.TitleTextColor = new SolidColorBrush(Colors.Blue);
			
    }
    //end eventHandler
}