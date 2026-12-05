//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
//end imports

public class CategoryChartHighFrequencyOnViewDestroy
{
    //begin eventHandler
    //WPF: System.Action
    public void CategoryChartHighFrequencyOnViewDestroy()
    {
        CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency").Stop();
    }
    //end eventHandler
}
