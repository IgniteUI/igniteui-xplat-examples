//begin imports
using IgniteUI.Blazor.Controls;
using System.Collections;
//end imports

public class DoughnutChartSelectionOnViewInit
{
    //begin eventHandler
    public void DoughnutChartSelectionOnViewInit()
    {
        // The readout opens with the first slice's figures, so it has something to say before the
        // reader clicks. It is not selected as well, the way Web Components select it: a ring series
        // has no slice selection to ask for here either -- it carries its ring and nothing else -- so
        // what the topic teaches, the click and the styling it applies, is what this shows.
        var series = CodeGenHelper.FindByName<IgbRingSeries>("ringSeries");
        // The readout is the selected slice's category over its share -- "Cooling" and "37%" -- or
        // "No Selection" and "0%" when nothing is selected.
        var data = series.DataSource as IList;
        dynamic item = data != null && data.Count > 0 ? data[0] : null;
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("selectedSlice").PrimitiveValue = item == null ? "No Selection" : (string)item.Category;
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("selectedSliceValue").PrimitiveValue = item == null ? "0%" : item.Value + "%";
    }
    //end eventHandler
}
