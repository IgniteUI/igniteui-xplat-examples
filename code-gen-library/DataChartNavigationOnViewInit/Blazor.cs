//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class DataChartNavigationOnViewInit
{
    //begin eventHandler
    // The chart opens zoomed in on the middle of the data, so the pan buttons have somewhere to move
    // the window to. Set once when the view is up rather than declared on the chart: a declared window
    // would be applied again whenever the chart is rendered again, undoing the reader's panning.
    public void DataChartNavigationOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<IgbDataChart>("content");
        chart.WindowRect = new Rect(0.2, 0.2, 0.6, 0.6);
    }
    //end eventHandler
}
