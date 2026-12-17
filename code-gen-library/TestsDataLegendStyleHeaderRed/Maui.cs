//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleHeaderRed
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleHeaderRed(object sender, DataLegendStylingRowEventArgs args)
    {         
            args.TitleTextColor = new SolidColorBrush(Colors.Red);
    }
    //end eventHandler
}