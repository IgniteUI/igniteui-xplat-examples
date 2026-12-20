//begin imports
using Infragistics.Maui.Controls.Charts;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
//end imports

public class EditorButtonGenerateHighFrequencyData
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonGenerateHighFrequencyData(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        CategoryChartFrequency.Generate(CodeGenHelper.GetDescription<XamCategoryChart>("content"));
    }
    //end eventHandler
}
