//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports

public class EditorButtonPieChartAnimation
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonPieChartAnimation(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        PieChartAnimation.Toggle(CodeGenHelper.GetDescription<XamPieChart>("content"));
    }
    //end eventHandler
}
