//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangeChartZoomEnabled
{
    //begin eventHandler
    // One switch for zooming in both directions, as the chart starts with both on.
    public void EditorChangeChartZoomEnabled(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<IgbDataChart>("content");
        var enabled = args.NewValue is bool b && b;
        chart.IsHorizontalZoomEnabled = enabled;
        chart.IsVerticalZoomEnabled = enabled;
    }
    //end eventHandler
}
