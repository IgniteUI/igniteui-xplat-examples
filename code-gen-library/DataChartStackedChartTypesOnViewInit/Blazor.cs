//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class DataChartStackedChartTypesOnViewInit
{
    //begin eventHandler
    // Both pairs of axes are declared so the series type editor can swap between them, but only the
    // pair the opening column stack is plotted against belongs on the chart; the bar pair is taken
    // off until a bar stack is picked.
    public void DataChartStackedChartTypesOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<IgbDataChart>("content");
        var catXAxis = CodeGenHelper.FindByName<IgbCategoryXAxis>("catXAxis");
        var numYAxis = CodeGenHelper.FindByName<IgbNumericYAxis>("numYAxis");
        chart.Axes.Clear();
        chart.Axes.Add(catXAxis);
        chart.Axes.Add(numYAxis);
    }
    //end eventHandler
}
