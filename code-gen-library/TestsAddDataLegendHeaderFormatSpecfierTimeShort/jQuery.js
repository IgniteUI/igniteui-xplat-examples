//begin imports
//end imports

// The igDataLegend widget takes its header format specifiers as options objects, each naming its type.
class TestsAddDataLegendHeaderFormatSpecfierTimeShort {
    //begin eventHandler
    testsAddDataLegendHeaderFormatSpecfierTimeShort() {
        var legend = $(CodeGenHelper.getDescription("secondary"));
        legend.igDataLegend("option", "headerFormatSpecifiers", [{
            type: "dateTimeFormatSpecifier",
            locale: "en-US",
            timeStyle: "short"
        }]);
    }
    //end eventHandler
}
