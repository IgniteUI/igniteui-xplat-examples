//begin imports
import com.infragistics.mobile.controls.IgaDataChart
import com.infragistics.mobile.controls.IgaCategoryXAxis
import com.infragistics.mobile.controls.IgaNumericYAxis
//end imports

public class DataChartStackedChartTypesOnViewInit {
    //begin eventHandler
    // Both pairs of axes are declared so the series type editor can swap between them, but only the
    // pair the opening column stack is plotted against belongs on the chart; the bar pair is taken
    // off until a bar stack is picked.
    public fun dataChartStackedChartTypesOnViewInit() {
        val chart = CodeGenHelper.getDescription<IgaDataChart>("content")!!
        val catXAxis = CodeGenHelper.findByName<IgaCategoryXAxis>("catXAxis")!!
        val numYAxis = CodeGenHelper.findByName<IgaNumericYAxis>("numYAxis")!!
        chart.axes!!.clear()
        chart.axes!!.add(catXAxis)
        chart.axes!!.add(numYAxis)
    }
    //end eventHandler
}
