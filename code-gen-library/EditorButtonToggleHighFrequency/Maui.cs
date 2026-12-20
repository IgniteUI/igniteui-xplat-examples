//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
//end imports

public class EditorButtonToggleHighFrequency
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonToggleHighFrequency(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        CategoryChartFrequency.Toggle();
    }
    //end eventHandler
}
