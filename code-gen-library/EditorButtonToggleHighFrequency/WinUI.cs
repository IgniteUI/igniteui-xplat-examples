//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
//end imports

public class EditorButtonToggleHighFrequency
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonToggleHighFrequency(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.Toggle();
        // The button names what it will do next.
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("ToggleUpdates").PrimitiveValue = frequency.RunningText();
    }
    //end eventHandler
}
