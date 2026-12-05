//begin imports
import com.infragistics.mobile.controls.IgaPieChart
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescription
import com.infragistics.mobile.controls.IgaSliceClickEventArgs
//end imports

public class PieChartExplosionSliceClick {
    //begin eventHandler
    public fun pieChartExplosionSliceClick(sender: Any?, args: IgaSliceClickEventArgs?) {
        val slice = args ?: return
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out.
        val explode = !slice.isExploded
        if (CodeGenHelper.findByName<IgaPropertyEditorPropertyDescription>("MultiSliceExplosionEditor")!!.primitiveValue != true) {
            CodeGenHelper.getDescription<IgaPieChart>("content")!!.explodedSlices!!.clear()
        }
        slice.isExploded = explode
    }
    //end eventHandler
}
