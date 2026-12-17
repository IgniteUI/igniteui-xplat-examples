//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsUpdateBadgeModeInSeriesAddedEvent
{
    //begin eventHandler
    //GTK: Infragistics.Maui.Controls.Charts.ChartSeriesEventHandler
    public void TestsUpdateBadgeModeInSeriesAddedEvent(object sender, ChartSeriesEventArgs args)
    {
          args.Series.LegendItemBadgeMode = LegendItemBadgeMode.MatchSeries;

    }
    //end eventHandler
}
