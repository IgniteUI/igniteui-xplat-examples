//begin imports
using Infragistics.Controls;
using Infragistics.Portable.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorButtonChartZoomIn
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartZoomIn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<DataChartView>("content");
        chart.ZoomIn(0.05);
    }
    //end eventHandler
}
