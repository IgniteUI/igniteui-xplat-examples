//begin imports
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescriptionChangedEventArgs
import com.infragistics.mobile.controls.IgaCategoryChart
//end imports

import com.infragistics.mobile.controls.CodeGenHelper

public class EditorChangeCategoryChartHighlightTarget {
    //begin eventHandler
    public fun editorChangeCategoryChartHighlightTarget(sender: Any?, args: IgaPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // One target at a time: the series under the pointer, the item under it, the whole category,
        // or nothing at all.
        val chart = CodeGenHelper.getDescription<IgaCategoryChart>("content")!!
        val target = args?.newValue?.toString()
        chart.isSeriesHighlightingEnabled = target == "Series"
        chart.isItemHighlightingEnabled = target == "Item"
        chart.isCategoryHighlightingEnabled = target == "Category"
    }
    //end eventHandler
}
