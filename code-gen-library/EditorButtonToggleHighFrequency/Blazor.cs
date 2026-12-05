//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorButtonToggleHighFrequency
{
    //begin eventHandler
    public void EditorButtonToggleHighFrequency(IgbPropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.Toggle();
        // The button names what it will do next.
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("toggleUpdates").PrimitiveValue = frequency.RunningText();
    }
    //end eventHandler
}
