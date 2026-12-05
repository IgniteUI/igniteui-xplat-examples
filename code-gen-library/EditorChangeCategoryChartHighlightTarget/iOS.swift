//begin imports
//end imports

public class EditorChangeCategoryChartHighlightTarget {
    //begin eventHandler
    public func editorChangeCategoryChartHighlightTarget(sender: Any?, args: IgsPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        guard let chart = CodeGenHelper.getDescription(IgsCategoryChart.self, "content") else { return }
        let target = args?.newValue as? String
        chart.isSeriesHighlightingEnabled = target == "Series"
        chart.isItemHighlightingEnabled = target == "Item"
        chart.isCategoryHighlightingEnabled = target == "Category"
    }
    //end eventHandler
}
