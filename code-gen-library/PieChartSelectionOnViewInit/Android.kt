//begin imports
import com.infragistics.mobile.controls.IgaPieChart;
import com.infragistics.mobile.controls.IgaDataAdapter;
//end imports

public class PieChartSelectionOnViewInit {
    //begin eventHandler
    //Kotlin: Action
    public fun pieChartSelectionOnViewInit() {
        // The sample opens with the Lighting slice selected, so the selection styling is visible
        // before the reader clicks. The chart selects a slice by its data item, and matches it by
        // reference, so the item is taken from the data the chart was given.
        val chart = CodeGenHelper.getDescription<IgaPieChart>("content")!!;
        val source = chart.itemsSource!!;
        val data = if (source is IgaDataAdapter) source else IgaDataAdapter.fromData(source);
        chart.selectedItem = data[3];
    }
    //end eventHandler
}
