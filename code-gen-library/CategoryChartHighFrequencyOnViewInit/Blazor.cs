//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class CategoryChartHighFrequencyOnViewInit
{
    //begin eventHandler
    public void CategoryChartHighFrequencyOnViewInit()
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        var chart = CodeGenHelper.GetDescription<IgbCategoryChart>("content");
        frequency.Generate(chart);
        frequency.RestartTimer(chart);
        // The readouts start from the figures the chart was generated with. The button already reads
        // Start, as the chart starts still.
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("refreshInfo").PrimitiveValue = frequency.RefreshText();
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("dataPointsInfo").PrimitiveValue = frequency.PointsText();
    }
    //end eventHandler
}
