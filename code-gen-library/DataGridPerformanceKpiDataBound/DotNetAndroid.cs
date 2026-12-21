//begin imports
using Infragistics.Controls.Grids;
using Infragistics.Core.Graphics;
//end imports

public class DataGridPerformanceKpiDataBound
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.DataBindingEventHandler
    public void DataGridPerformanceKpiDataBound(object sender, DataBindingEventArgs args)
    {
        var value = System.Convert.ToDouble(args.ResolvedValue);
        if (value < 20.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromArgb((byte)(0xFF), (byte)(0xFF), (byte)(0x13), (byte)(0x4A)));
        }
        else if (value > 80.0)
        {
            args.CellInfo.Background = new SolidColorBrush(Color.FromArgb((byte)(0xFF), (byte)(0x4E), (byte)(0xB8), (byte)(0x62)));
        }
    }
    //end eventHandler
}
