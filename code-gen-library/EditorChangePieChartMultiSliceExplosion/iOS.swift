//begin imports
//end imports

public class EditorChangePieChartMultiSliceExplosion {
    //begin eventHandler
    public func editorChangePieChartMultiSliceExplosion(sender: Any?, args: IgsPropertyEditorPropertyDescriptionChangedEventArgs?) {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (args?.newValue as? Bool) != true {
            CodeGenHelper.getDescription(IgsPieChart.self, "content")!.explodedSlices!.clear()
        }
    }
    //end eventHandler
}
