//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleGroupRow1
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleGroupRow1(object sender, DataLegendStylingRowEventArgs args)
    {  																	
		 switch (args.GroupName)
		 {
			 case "Group1":
				 args.TitleText = "Collection 1";
				 args.TitleTextColor = new SolidColorBrush(Colors.Blue);
				 break;
			 case "Group2":
				 args.TitleText = "Collection 2";
				 args.TitleTextColor = new SolidColorBrush(Colors.Red);
				 break;			 
		 }
    }
    //end eventHandler
}