//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Portable.Description;

//end imports

public class CategoryChartHighFrequencyOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void CategoryChartHighFrequencyOnViewInit()
    {
        CategoryChartFrequency.Generate(CodeGenHelper.GetDescription<CategoryChartView>("content"));
        CategoryChartFrequency.RestartTimer(CodeGenHelper.GetDescription<CategoryChartView>("content"));
    }
    //end eventHandler
}
