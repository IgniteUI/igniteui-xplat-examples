//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Charts;
using Infragistics.Core;
//end imports

public class ZoomSliderOverviewSliderWindowChanged
{
    //begin eventHandler
    //WPF: Infragistics.Controls.RectChangedEventHandler
    // The zoom slider's range moved: the main chart shows the same horizontal range. Its vertical window
    // is fitted when the chart reports the change (ZoomSliderOverviewChartWindowChanged).
    public void ZoomSliderOverviewSliderWindowChanged(object sender, RectChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var window = args.NewRect;
        var chartWindow = chart.ActualWindowRect;
        chart.WindowRect = new Rect(window.Left, chartWindow.Top, window.Width, chartWindow.Height);
    }
    //end eventHandler
}
