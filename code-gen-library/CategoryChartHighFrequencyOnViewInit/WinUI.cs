//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
//end imports

public class CategoryChartHighFrequencyOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void CategoryChartHighFrequencyOnViewInit()
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
        frequency.Generate(chart);
        frequency.RestartTimer(chart);
        // The readouts start from the figures the chart was generated with. The button already reads
        // Start, as the chart starts still.
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("RefreshInfo").PrimitiveValue = frequency.RefreshText();
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("DataPointsInfo").PrimitiveValue = frequency.PointsText();
    }
    //end eventHandler
}
