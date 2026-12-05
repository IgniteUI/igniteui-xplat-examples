//begin imports
import com.infragistics.mobile.controls.IgaPieChart
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescriptionChangedEventArgs
//end imports

public class EditorChangePieChartMultiSliceExplosion {
    //begin eventHandler
    public fun editorChangePieChartMultiSliceExplosion(sender: Any?, args: IgaPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (args?.newValue != true) {
            CodeGenHelper.getDescription<IgaPieChart>("content")!!.explodedSlices!!.clear()
        }
    }
    //end eventHandler
}
