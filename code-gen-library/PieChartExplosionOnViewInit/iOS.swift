//begin imports
//end imports

public class PieChartExplosionOnViewInit {
    //begin eventHandler
    //Swift: Action
    public func pieChartExplosionOnViewInit() {
        // The sample opens with the Residential and Heating slices out. It is said here rather than
        // in the markup, which is applied again whenever the view renders and would put back slices
        // the reader has clicked in.
        let chart = CodeGenHelper.getDescription(IgsPieChart.self, "content")!
        chart.explodedSlices!.add(item: 1)
        chart.explodedSlices!.add(item: 2)
    }
    //end eventHandler
}
