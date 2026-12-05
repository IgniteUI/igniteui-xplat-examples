//begin imports
import com.infragistics.mobile.controls.IgaRingSeries;
import com.infragistics.mobile.controls.IgaSliceClickEventArgs;
import com.infragistics.mobile.controls.IgaPropertyEditorPropertyDescription;
import com.infragistics.mobile.controls.IgaDataAdapter;
import java.util.Locale;
//end imports

public class DoughnutChartSelectionSliceClick {
    //begin eventHandler
    public fun doughnutChartSelectionSliceClick(sender: Any?, args: IgaSliceClickEventArgs?) {
        val series = CodeGenHelper.findByName<IgaRingSeries>("ringSeries")!!;
        val index = if (args!!.isSelected) args.index else -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        val source = series.dataSource;
        val data = if (source == null) null else if (source is IgaDataAdapter) source else IgaDataAdapter.fromData(source);
        val item = if (index >= 0 && data != null && index < data.count) data[index] as EnergyGlobalDemandItem else null;
        CodeGenHelper.findByName<IgaPropertyEditorPropertyDescription>("SelectedSlice")!!.primitiveValue = if (item == null) "No Selection" else item.Category.orEmpty();
        CodeGenHelper.findByName<IgaPropertyEditorPropertyDescription>("SelectedSliceValue")!!.primitiveValue = if (item == null) "0%" else String.format(Locale.ROOT, "%.0f", item.Value) + "%";
    }
    //end eventHandler
}
