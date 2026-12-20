//begin imports
using Infragistics.Portable.Description;
using Infragistics.Controls.Charts;
//end imports

public class CategoryChartHighVolumeOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void CategoryChartHighVolumeOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<CategoryChartView>("content");
        chart.DataSource = CategoryChartVolumeData.Generate(CategoryChartVolumeData.Count);
    }
    //end eventHandler
}
