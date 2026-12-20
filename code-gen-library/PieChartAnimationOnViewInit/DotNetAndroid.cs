//begin imports
using Infragistics.Portable.Description;
using Infragistics.Controls.Charts;
//end imports

public class PieChartAnimationOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void PieChartAnimationOnViewInit()
    {
        PieChartAnimation.Start(CodeGenHelper.GetDescription<PieChartView>("content"));
    }
    //end eventHandler
}
