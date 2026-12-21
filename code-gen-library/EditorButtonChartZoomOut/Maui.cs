//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports

public class EditorButtonChartZoomOut
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartZoomOut(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        chart.ZoomOut(0.05);
    }
    //end eventHandler
}
