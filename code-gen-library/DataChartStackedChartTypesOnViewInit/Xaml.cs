//begin imports
using Infragistics.Controls.Charts;
//end imports

public class DataChartStackedChartTypesOnViewInit
{
    //begin eventHandler
    // Both pairs of axes are declared so the series type editor can swap between them, but only the
    // pair the opening column stack is plotted against belongs on the chart; the bar pair is taken
    // off until a bar stack is picked.
    //WPF: System.Action
    public void DataChartStackedChartTypesOnViewInit()
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var catXAxis = CodeGenHelper.FindByName<CategoryXAxis>("catXAxis");
        var numYAxis = CodeGenHelper.FindByName<NumericYAxis>("numYAxis");
        chart.Axes.Clear();
        chart.Axes.Add(catXAxis);
        chart.Axes.Add(numYAxis);
    }
    //end eventHandler
}
