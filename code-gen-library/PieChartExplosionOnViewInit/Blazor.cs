//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class PieChartExplosionOnViewInit
{
    //begin eventHandler
    public void PieChartExplosionOnViewInit()
    {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        var chart = CodeGenHelper.GetDescription<IgbPieChart>("content");
        chart.ExplodedSlices = new int[] { 1, 2 };
    }
    //end eventHandler
}
