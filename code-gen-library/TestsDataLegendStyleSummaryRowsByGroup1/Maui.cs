//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleSummaryRowsByGroup1
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleSummaryRowsByGroup1(object sender, DataLegendStylingRowEventArgs args)
    {  																	
		 switch (args.GroupName)
		 {
			 case "Group1":
				 args.TitleText = "The Total";
				 args.TitleTextColor = new SolidColorBrush(Colors.Blue);
				 break;
			 case "Group2":
				 args.TitleText = "The Total";
				 args.TitleTextColor = new SolidColorBrush(Colors.Red);
				 break;
		 }
    }
    //end eventHandler
}