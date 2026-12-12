//begin imports
//end imports

// The igDataLegend widget takes its header format specifiers as options objects, each naming its type.
class TestsAddDataLegendHeaderFormatSpecfierLongWeekday {
    //begin eventHandler
    testsAddDataLegendHeaderFormatSpecfierLongWeekday() {
        // TODO: lond weekday cannot currently be set in WPF
        var legend = $(CodeGenHelper.getDescription("secondary"));
        legend.igDataLegend("option", "headerFormatSpecifiers", [{
            type: "dateTimeFormatSpecifier",
            locale: "en-US",
            dateStyle: "short"
        }]);
    }
    //end eventHandler
}
