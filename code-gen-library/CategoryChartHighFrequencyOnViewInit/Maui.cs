//begin imports
using Infragistics.Maui.Controls.Charts;
using Infragistics.Portable.Description;

//end imports

public class CategoryChartHighFrequencyOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void CategoryChartHighFrequencyOnViewInit()
    {
        CategoryChartFrequency.Generate(CodeGenHelper.GetDescription<XamCategoryChart>("content"));
        CategoryChartFrequency.RestartTimer(CodeGenHelper.GetDescription<XamCategoryChart>("content"));
    }
    //end eventHandler
}
