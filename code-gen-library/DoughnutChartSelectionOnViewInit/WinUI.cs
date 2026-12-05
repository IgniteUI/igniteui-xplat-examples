//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using System.Collections;
//end imports

public class DoughnutChartSelectionOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void DoughnutChartSelectionOnViewInit()
    {
        // The readout opens with the first slice's figures, so it has something to say before the
        // reader clicks. It is not selected as well, the way the web platforms select it: a ring
        // series has no slice selection to ask for here -- the collection is on the chart and holds
        // slices rather than their indexes -- so what the topic teaches, the click and the styling
        // it applies, is what this shows. The rest waits for the API to match.
        var series = CodeGenHelper.FindByName<RingSeries>("ringSeries");
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.ItemsSource as IList;
        var item = data != null && data.Count > 0 ? (EnergyGlobalDemandItem)data[0] : null;
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("SelectedSlice").PrimitiveValue = item == null ? "No Selection" : item.Category;
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("SelectedSliceValue").PrimitiveValue = item == null ? "0%" : item.Value + "%";
    }
    //end eventHandler
}
