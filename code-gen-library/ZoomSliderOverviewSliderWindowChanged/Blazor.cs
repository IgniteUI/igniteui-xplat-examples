//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class ZoomSliderOverviewSliderWindowChanged
{
    //begin eventHandler
    // The zoom slider's range moved: the main chart shows the same horizontal range. Its vertical window
    // is fitted when the chart reports the change (ZoomSliderOverviewChartWindowChanged).
    public void ZoomSliderOverviewSliderWindowChanged(IgbRectChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<IgbDataChart>("content");
        var window = args.NewRect;
        var chartWindow = chart.GetCurrentActualWindowRect()!;
        chart.WindowRect = new Rect(window.Left, chartWindow.Top, window.Width, chartWindow.Height);
    }
    //end eventHandler
}
