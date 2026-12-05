//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangeCategoryChartHighlightTarget
{
    //begin eventHandler
    public void EditorChangeCategoryChartHighlightTarget(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        var chart = CodeGenHelper.GetDescription<IgbCategoryChart>("content");
        var target = args.NewValue?.ToString();
        chart.IsSeriesHighlightingEnabled = target == "Series";
        chart.IsItemHighlightingEnabled = target == "Item";
        chart.IsCategoryHighlightingEnabled = target == "Category";
    }
    //end eventHandler
}
