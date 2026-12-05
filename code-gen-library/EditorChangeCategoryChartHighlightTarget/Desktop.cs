//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorChangeCategoryChartHighlightTarget
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeCategoryChartHighlightTarget(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
        var target = args.NewValue?.ToString();
        chart.IsSeriesHighlightingEnabled = target == "Series";
        chart.IsItemHighlightingEnabled = target == "Item";
        chart.IsCategoryHighlightingEnabled = target == "Category";
    }
    //end eventHandler
}
