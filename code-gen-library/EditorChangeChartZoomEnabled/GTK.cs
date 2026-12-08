//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorChangeChartZoomEnabled
{
    //begin eventHandler
    // One switch for zooming in both directions, as the chart starts with both on.
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeChartZoomEnabled(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var enabled = args.NewValue is bool b && b;
        chart.IsHorizontalZoomEnabled = enabled;
        chart.IsVerticalZoomEnabled = enabled;
    }
    //end eventHandler
}
