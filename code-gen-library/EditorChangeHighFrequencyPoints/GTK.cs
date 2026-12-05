//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
//end imports

public class EditorChangeHighFrequencyPoints
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighFrequencyPoints(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.Points = System.Convert.ToInt32(args.NewValue);
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("DataPointsInfo").PrimitiveValue = frequency.PointsText();
    }
    //end eventHandler
}
