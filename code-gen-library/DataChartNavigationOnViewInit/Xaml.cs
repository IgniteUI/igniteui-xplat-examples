//begin imports
using Infragistics.Controls.Charts;
//end imports

public class DataChartNavigationOnViewInit
{
    //begin eventHandler
    // The chart opens zoomed in on the middle of the data, so the pan buttons have somewhere to move
    // the window to. Set once when the view is up rather than declared on the chart: a declared window
    // would be applied again whenever the chart is rendered again, undoing the reader's panning.
    //WPF: System.Action
    public void DataChartNavigationOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        // Taken as it stands rather than named, since the type of the window rectangle differs by
        // platform, as the pan buttons do.
        var rect = chart.ActualWindowRect;
        rect.X = 0.2;
        rect.Y = 0.2;
        rect.Width = 0.6;
        rect.Height = 0.6;
        chart.WindowRect = rect;
    }
    //end eventHandler
}
