//begin imports
//end imports

public class PieChartSelectionOnViewInit {
    //begin eventHandler
    //Swift: Action
    public func pieChartSelectionOnViewInit() {
        // The sample opens with the Lighting slice selected, so the selection styling is visible
        // before the reader clicks. The chart selects a slice by its data item, and matches it by
        // reference, so the item is taken from the data the chart was given.
        let chart = CodeGenHelper.getDescription(IgsPieChart.self, "content")!
        chart.selectedItem = chart.itemsSource![3]
    }
    //end eventHandler
}
