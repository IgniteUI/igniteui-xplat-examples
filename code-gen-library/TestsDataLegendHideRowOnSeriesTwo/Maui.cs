//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendHideRowOnSeriesTwo
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendHideRowOnSeriesTwo(object sender, DataLegendStylingRowEventArgs args)
    {         
		if (args.SeriesTitle == "Two")
			args.IsRowVisible = false;
    }
    //end eventHandler
}