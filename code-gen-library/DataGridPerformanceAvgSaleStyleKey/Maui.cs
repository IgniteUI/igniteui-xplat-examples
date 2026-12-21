//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPerformanceAvgSaleStyleKey
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.CellStyleRequestedEventHandler
    public void DataGridPerformanceAvgSaleStyleKey(object sender, CellStyleRequestedEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        var row = grid.ActualDataSource.GetItemAtIndex(args.RowNumber) as SalesPerson;
        if (row != null && row.Change >= 0)
        {
            args.StyleKey = "priceShiftUp";
        }
        else
        {
            args.StyleKey = "priceShiftDown";
        }
    }
    //end eventHandler
}
