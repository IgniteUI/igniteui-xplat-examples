//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleSeriesColumnsByGroup1
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleColumnHandler
    public void TestsDataLegendStyleSeriesColumnsByGroup1(object sender, DataLegendStylingColumnEventArgs args)
    {         
        switch (args.GroupName)
		{
			case "Group1":			  
				args.LabelText = "Value";
				args.LabelTextColor = new SolidColorBrush(Colors.Blue);
				args.ValueTextColor = new SolidColorBrush(Colors.Blue);
				break;
			case "Group2":
				args.LabelText = "Value";
				args.LabelTextColor = new SolidColorBrush(Colors.Red);
				args.ValueTextColor = new SolidColorBrush(Colors.Red);
			   break;
				 
		}
    }
    //end eventHandler
}