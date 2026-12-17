//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendHideBadgeOnSeriesTwo
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendHideBadgeOnSeriesTwo(object sender, DataLegendStylingRowEventArgs args)
    {         
		if (args.SeriesTitle == "Two")
			args.IsBadgeVisible = false;
    }
    //end eventHandler
}