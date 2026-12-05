//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Charts;
using System.Collections;
//end imports

public class PieChartSelectionOnViewInit
{
    //begin eventHandler
    //WPF: System.Action
    public void PieChartSelectionOnViewInit()
    {
        // The sample opens with the Lighting slice selected, so the selection styling is visible
        // before the reader clicks. The chart selects a slice by its data item, and matches it by
        // reference, so the item is taken from the data the chart was given.
        var chart = CodeGenHelper.GetDescription<XamPieChart>("content");
        var data = (IList)chart.ItemsSource;
        chart.SelectedItem = data[3];
    }
    //end eventHandler
}
