//begin imports
//end imports

public class PieChartExplosionSliceClick {
    //begin eventHandler
    public func pieChartExplosionSliceClick(sender: Any?, args: IgsSliceClickEventArgs?) {
        guard let args = args else { return }
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out.
        let explode = !args.isExploded
        if (CodeGenHelper.findByName(IgsPropertyEditorPropertyDescription.self, "MultiSliceExplosionEditor")!.primitiveValue as? Bool) != true {
            CodeGenHelper.getDescription(IgsPieChart.self, "content")!.explodedSlices!.clear()
        }
        args.isExploded = explode
    }
    //end eventHandler
}
