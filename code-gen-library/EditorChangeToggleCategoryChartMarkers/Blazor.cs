//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangeToggleCategoryChartMarkers
{
    //begin eventHandler
    public void EditorChangeToggleCategoryChartMarkers(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // Checked shows a circle on every point; unchecked takes the markers away.
        var chart = CodeGenHelper.GetDescription<IgbCategoryChart>("content");
        var visible = args.NewValue is bool b && b;
        chart.MarkerTypes.Clear();
        chart.MarkerTypes.Add(visible ? MarkerType.Circle : MarkerType.None);
    }
    //end eventHandler
}
