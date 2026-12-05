//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class CategoryChartHighFrequencyOnViewDestroy
{
    //begin eventHandler
    public void CategoryChartHighFrequencyOnViewDestroy()
    {
        CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency").Stop();
    }
    //end eventHandler
}
