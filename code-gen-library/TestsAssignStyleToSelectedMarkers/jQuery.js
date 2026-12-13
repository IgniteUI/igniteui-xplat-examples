//begin imports
//end imports

// The chart widget's assigningCategoryMarkerStyle event: its arguments are an object whose fill and
// stroke the widget reads back once the handler returns.
class TestsAssignStyleToSelectedMarkers {
    //begin eventHandler
    testsAssignStyleToSelectedMarkers(sender, args) {
        if (args.selectionHighlightingInfo != null) {
            args.fill = "blue";
            args.stroke = "black";
            args.highlightingHandled = true;
        }
    }
    //end eventHandler
}
