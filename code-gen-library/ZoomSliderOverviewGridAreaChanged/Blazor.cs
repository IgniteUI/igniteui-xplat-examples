//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class ZoomSliderOverviewGridAreaChanged
{
    //begin eventHandler
    // The main chart's plot area moved or resized: the zoom slider's track and the overview chart's plot
    // area are lined up under it, and the overview chart's plot area ends above the slider's bar.
    // A property the sample has not set reads back here as the .NET default rather than as the chart's
    // own, so the main chart is given its right margin explicitly: the 30 pixels it would otherwise leave
    // automatically for its last x-axis label. The slider's track insets and bar extent are set by the
    // sample, so they read back as they are.
    public void ZoomSliderOverviewGridAreaChanged(IgbRectChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<IgbDataChart>("content");
        var overviewChart = CodeGenHelper.GetDescription<IgbDataChart>("belowContent");
        var slider = CodeGenHelper.GetDescription<IgbZoomSlider>("belowContentOverlay");
        var plotArea = args.NewRect;
        var insetLeft = plotArea.Left;
        var insetRight = 30.0;
        if (chart.RightMargin != insetRight)
        {
            chart.RightMargin = insetRight;
        }

        slider.StartInset = insetLeft - slider.TrackStartInset;
        slider.EndInset = insetRight - slider.TrackEndInset;

        overviewChart.LeftMargin = insetLeft;
        overviewChart.RightMargin = insetRight;
        overviewChart.BottomMargin = slider.BarExtent;
    }
    //end eventHandler
}
