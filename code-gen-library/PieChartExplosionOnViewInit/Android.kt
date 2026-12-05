//begin imports
import com.infragistics.mobile.controls.IgaPieChart
//end imports

public class PieChartExplosionOnViewInit {
    //begin eventHandler
    //Kotlin: Action
    public fun pieChartExplosionOnViewInit() {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        val chart = CodeGenHelper.getDescription<IgaPieChart>("content")!!
        chart.explodedSlices!!.add(1)
        chart.explodedSlices!!.add(2)
    }
    //end eventHandler
}
