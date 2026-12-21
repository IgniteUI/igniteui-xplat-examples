//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPerformancePercentStyleKey
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformancePercentStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value >= 0)
        {
            args.StyleKey = "pricePercentUp";
        }
        else
        {
            args.StyleKey = "pricePercentDown";
        }
    }
    //end eventHandler
}
