//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangeHighFrequencyPoints
{
    //begin eventHandler
    public void EditorChangeHighFrequencyPoints(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.Points = System.Convert.ToInt32(args.NewValue);
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("dataPointsInfo").PrimitiveValue = frequency.PointsText();
    }
    //end eventHandler
}
