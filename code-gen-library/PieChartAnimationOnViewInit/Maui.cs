//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Charts;
//end imports

public class PieChartAnimationOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void PieChartAnimationOnViewInit()
    {
        PieChartAnimation.Start(CodeGenHelper.GetDescription<XamPieChart>("content"));
    }
    //end eventHandler
}
