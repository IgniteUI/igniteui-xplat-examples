//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorChangeToggleCategoryChartMarkers
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeToggleCategoryChartMarkers(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // Checked shows a circle on every point; unchecked takes the markers away.
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
        var visible = args.NewValue is bool b && b;
        chart.MarkerTypes.Clear();
        chart.MarkerTypes.Add(visible ? MarkerType.Circle : MarkerType.None);
    }
    //end eventHandler
}
