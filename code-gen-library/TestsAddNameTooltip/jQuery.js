//begin imports
//end imports

// Gives each of the chart's series (not its layers) a tooltip showing the hovered item's Name, through
// the igDataChart widget's series options: a series shows a tooltip once showTooltip is set, with the
// tooltipTemplate markup, whose ${...} the widget fills from the tooltip's arguments (item among them).
class TestsAddNameTooltip {
    //begin eventHandler
    testsAddNameTooltip() {
        var chart = $(CodeGenHelper.getDescription("content"));
        var series = chart.igDataChart("option", "series") || [];
        var updates = [];
        for (var i = 0; i < series.length; i++) {
            // Layers keep their whole type names in the widget's options (CategoryToolTipLayer is
            // categoryToolTipLayer); series drop the Series suffix.
            if (!/Layer$/.test(series[i].type)) {
                updates.push({
                    name: series[i].name,
                    showTooltip: true,
                    tooltipTemplate: "<div class='ui-chart-default-tooltip-content'>${item.Name}</div>"
                });
            }
        }
        chart.igDataChart("option", "series", updates);
    }
    //end eventHandler
}
