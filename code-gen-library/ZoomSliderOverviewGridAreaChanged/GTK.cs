//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Navigation;
//end imports

public class ZoomSliderOverviewGridAreaChanged
{
    //begin eventHandler
    //WPF: Infragistics.Controls.ScreenRectChangedEventHandler
    // The main chart's plot area moved or resized: the zoom slider's track and the overview chart's plot
    // area are lined up under it, and the overview chart's plot area ends above the slider's bar.
    public void ZoomSliderOverviewGridAreaChanged(object sender, ScreenRectChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var overviewChart = CodeGenHelper.GetDescription<XamDataChart>("belowContent");
        var slider = CodeGenHelper.GetDescription<XamZoomSlider>("belowContentOverlay");
        var plotArea = args.NewRect;
        var insetLeft = plotArea.Left;
        // With no right margin of its own, the chart leaves its automatic margin to the right of the plot
        // area, the room its last x-axis label needs.
        var insetRight = double.IsNaN(chart.RightMargin) ? chart.AutoMarginWidth : chart.RightMargin;

        slider.StartInset = insetLeft - slider.TrackStartInset;
        slider.EndInset = insetRight - slider.TrackEndInset;

        overviewChart.LeftMargin = insetLeft;
        overviewChart.RightMargin = insetRight;
        overviewChart.BottomMargin = slider.BarExtent;
    }
    //end eventHandler
}
