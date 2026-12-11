//begin imports
//end imports

// Gives each of the chart's series (not its layers) a tooltip of static text, through the widgets'
// options. A category chart makes its own series and gives each of them its tooltipTemplate; a data
// chart's series show a tooltip once their showTooltip option is set, with their tooltipTemplate.
class TestsAddStaticTextTooltip {
    //begin eventHandler
    testsAddStaticTextTooltip() {
        var content = $(CodeGenHelper.getDescription("content"));
        var template = "<div class='ui-chart-default-tooltip-content'>text</div>";
        if (content.data("igCategoryChart")) {
            content.igCategoryChart("option", "tooltipTemplate", template);
            return;
        }
        var series = content.igDataChart("option", "series") || [];
        var updates = [];
        for (var i = 0; i < series.length; i++) {
            // Layers keep their whole type names in the widget's options; series drop the Series suffix.
            if (!/Layer$/.test(series[i].type)) {
                updates.push({ name: series[i].name, showTooltip: true, tooltipTemplate: template });
            }
        }
        content.igDataChart("option", "series", updates);
    }
    //end eventHandler
}
