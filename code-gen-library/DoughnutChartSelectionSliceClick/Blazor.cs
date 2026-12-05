//begin imports
using IgniteUI.Blazor.Controls;
using System.Collections;
//end imports

public class DoughnutChartSelectionSliceClick
{
    //begin eventHandler
    public void DoughnutChartSelectionSliceClick(IgbSliceClickEventArgs args)
    {
        // A click that selects reports which slice; a click that clears the selection reports that.
        var series = CodeGenHelper.FindByName<IgbRingSeries>("ringSeries");
        var index = args.IsSelected ? args.Index : -1;
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.DataSource as IList;
        dynamic item = index >= 0 && data != null && index < data.Count ? data[index] : null;
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("selectedSlice").PrimitiveValue = item == null ? "No Selection" : (string)item.Category;
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("selectedSliceValue").PrimitiveValue = item == null ? "0%" : item.Value + "%";
    }
    //end eventHandler
}
