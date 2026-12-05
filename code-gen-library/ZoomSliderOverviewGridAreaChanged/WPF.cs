//begin imports
using Infragistics;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Navigation;
using System;
using System.Windows;
using System.Windows.Threading;
//end imports

public class ZoomSliderOverviewGridAreaChanged
{
    //begin eventHandler
    //WPF: Infragistics.RectChangedEventHandler
    // The main chart's plot area moved or resized: the zoom slider's track and the overview chart's plot
    // area are lined up under it, and the overview chart's plot area ends above the slider's bar.
    // Here the axes are laid out by the chart's template rather than by margins, so the plot areas are
    // located through their series, once the layout pass that moved them has finished, and the overview
    // chart's padding takes up the difference.
    public void ZoomSliderOverviewGridAreaChanged(object sender, RectChangedEventArgs args)
    {
        var overviewChart = CodeGenHelper.GetDescription<XamDataChart>("belowContent");
        var slider = CodeGenHelper.GetDescription<XamZoomSlider>("belowContentOverlay");
        var mainSeries = CodeGenHelper.FindByName<BubbleSeries>("mainHighIncomeSeries");
        var overviewSeries = CodeGenHelper.FindByName<BubbleSeries>("zoomHighIncomeSeries");

        slider.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
        {
            if (mainSeries.ActualWidth <= 0 || overviewSeries.ActualWidth <= 0 || slider.ActualWidth <= 0)
            {
                return;
            }

            var mainLeft = mainSeries.TranslatePoint(new Point(0, 0), slider).X;
            var mainRight = mainLeft + mainSeries.ActualWidth;
            slider.StartInset = mainLeft - slider.TrackStartInset;
            slider.EndInset = slider.ActualWidth - mainRight - slider.TrackEndInset;

            var overviewTopLeft = overviewSeries.TranslatePoint(new Point(0, 0), slider);
            var overviewRight = overviewTopLeft.X + overviewSeries.ActualWidth;
            var overviewBottom = overviewTopLeft.Y + overviewSeries.ActualHeight;
            var barTop = slider.ActualHeight - slider.BarExtent;
            var padding = overviewChart.Padding;
            overviewChart.Padding = new Thickness(
                Math.Max(0, padding.Left + (mainLeft - overviewTopLeft.X)),
                padding.Top,
                Math.Max(0, padding.Right + (overviewRight - mainRight)),
                Math.Max(0, padding.Bottom + (overviewBottom - barTop)));
        }));
    }
    //end eventHandler
}
