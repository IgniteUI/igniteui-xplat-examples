//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class DoughnutChartExplosionSliceClick
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.SliceClickEventHandler
    public void DoughnutChartExplosionSliceClick(object sender, SliceClickEventArgs e)
    {
        // Runs in the host: the chart consumes this event argument synchronously.
        e.IsExploded = !e.IsExploded;
    }
    //end eventHandler
}
