//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Charts;
//end imports

public class PieChartExplosionOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void PieChartExplosionOnViewInit()
    {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        var chart = CodeGenHelper.GetDescription<XamPieChart>("content");
        chart.ExplodedSlices.Add(1);
        chart.ExplodedSlices.Add(2);
    }
    //end eventHandler
}
