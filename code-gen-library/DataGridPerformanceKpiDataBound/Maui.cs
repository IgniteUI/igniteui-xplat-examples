//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPerformanceKpiDataBound
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void DataGridPerformanceKpiDataBound(object sender, DataBindingEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value < 20.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(0xFF), (int)(0x13), (int)(0x4A), (int)(0xFF)));
        }
        else if (value > 80.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromRgba((int)(0x4E), (int)(0xB8), (int)(0x62), (int)(0xFF)));
        }
    }
    //end eventHandler
}
