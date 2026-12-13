//begin imports
//end imports

// The chart widget's assigningCategoryStyle event: its arguments are an object whose fill, stroke and
// the rest the widget reads back once the handler returns.
class TestsAssignStyleToNegativeShapes {
    //begin eventHandler
    testsAssignStyleToNegativeShapes(sender, args) {
        if (args.selectionHighlightingInfo != null && args.isNegativeShape) {
            args.fill = "blue";
            args.stroke = "black";
            args.highlightingHandled = true;
        }
    }
    //end eventHandler
}
