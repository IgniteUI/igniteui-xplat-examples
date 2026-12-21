//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPerformanceAvgSaleDataBound
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void DataGridPerformanceAvgSaleDataBound(object sender, DataBindingEventArgs args)
    {
        var item = args.CellInfo.RowItem as SalesPerson;
        if (item == null) return;

        if (item.AvgSaleHeat > 0)
        {
            var p = item.AvgSaleHeat;
            var r = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            var g = (byte)System.Math.Round(1.0 * 255.0);
            var b = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(r), (int)(g), (int)(b), (int)(0xFF)));
        }
        else if (item.AvgSaleHeat < 0)
        {
            var p = item.AvgSaleHeat * -1.0;
            var r = (byte)System.Math.Round(1.0 * 255.0);
            var g = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            var b = (byte)System.Math.Round((1.0 + (0.0 - 1.0) * p) * 255.0);
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(r), (int)(g), (int)(b), (int)(0xFF)));
        }
        else
        {
            args.CellInfo.Background = new SolidColorBrush(Colors.White);
        }
    }
    //end eventHandler
}
