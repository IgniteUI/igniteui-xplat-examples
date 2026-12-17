//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleHeaderWithCurrent
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleHeaderWithCurrent(object sender, DataLegendStylingRowEventArgs args)
    {
         args.TitleText = "Current:" + args.TitleText;
    }
    //end eventHandler
}