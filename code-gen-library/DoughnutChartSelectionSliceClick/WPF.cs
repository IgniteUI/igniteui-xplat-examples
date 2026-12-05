//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using System.Collections;
//end imports

public class DoughnutChartSelectionSliceClick
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.SliceClickEventHandler
    public void DoughnutChartSelectionSliceClick(object sender, SliceClickEventArgs e)
    {
        // WPF's Arc style uses Manual selection. Apply the toggle while the
        // event is executing in the host, before reporting the new selection.
        e.IsSelected = !e.IsSelected;
        // A click that selects reports which slice; a click that clears the selection reports that.
        var series = CodeGenHelper.FindByName<RingSeries>("ringSeries");
        var index = e.IsSelected ? e.Index : -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.ItemsSource as IList;
        var item = index >= 0 && data != null && index < data.Count ? (EnergyGlobalDemandItem)data[index] : null;
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("SelectedSlice").PrimitiveValue = item == null ? "No Selection" : item.Category;
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("SelectedSliceValue").PrimitiveValue = item == null ? "0%" : item.Value + "%";
    }
    //end eventHandler
}
