//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Charts;
//end imports

public class CategoryChartHighVolumeOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void CategoryChartHighVolumeOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
        chart.ItemsSource = CategoryChartVolumeData.Generate(CategoryChartVolumeData.Count);
    }
    //end eventHandler
}
