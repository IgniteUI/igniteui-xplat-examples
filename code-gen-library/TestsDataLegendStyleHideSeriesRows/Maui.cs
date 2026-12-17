//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsDataLegendStyleHideSeriesRows
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Charts.DataLegendStyleRowHandler
    public void TestsDataLegendStyleHideSeriesRows(object sender, DataLegendStylingRowEventArgs args)
    {  																	
		 
		args.IsRowVisible = false;
		
    }
    //end eventHandler
}