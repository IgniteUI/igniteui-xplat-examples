//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleSeriesRows2
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleSeriesRows2(object sender, DataLegendStylingRowEventArgs args)
    {  																	
		 switch (args.SeriesTitle)
		 {
			 case "Financial1":
				 args.TitleText = "F1";
				 args.TitleTextColor = new SolidColorBrush(Colors.Blue);
				 break;
			 case "Financial2":
				 args.TitleText = "F2";
				 args.TitleTextColor = new SolidColorBrush(Colors.Orange);
				 break;
		 }
    }
    //end eventHandler
}