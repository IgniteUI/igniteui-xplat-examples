//begin imports
import com.infragistics.mobile.controls.IgaRingSeries;
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescription;
import com.infragistics.mobile.controls.IgaDataAdapter;
import java.util.Locale;
//end imports

public class DoughnutChartSelectionOnViewInit {
    //begin eventHandler
    //Kotlin: Action
    public fun doughnutChartSelectionOnViewInit() {
        val series = CodeGenHelper.findByName<IgaRingSeries>("ringSeries")!!;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        val source = series.dataSource;
        val data = if (source == null) null else if (source is IgaDataAdapter) source else IgaDataAdapter.fromData(source);
        val item = if (data != null && data.count > 0) data[0] as EnergyGlobalDemandItem else null;
        CodeGenHelper.findByName<IgaPropertyEditorPropertyDescription>("SelectedSlice")!!.primitiveValue = if (item == null) "No Selection" else item.Category.orEmpty();
        CodeGenHelper.findByName<IgaPropertyEditorPropertyDescription>("SelectedSliceValue")!!.primitiveValue = if (item == null) "0%" else String.format(Locale.ROOT, "%.0f", item.Value) + "%";
    }
    //end eventHandler
}
