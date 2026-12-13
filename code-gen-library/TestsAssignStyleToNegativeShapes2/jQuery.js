//begin imports
//end imports

// The chart widget's assigningCategoryStyle event: its arguments are an object whose fill, stroke and
// the rest the widget reads back once the handler returns.
class TestsAssignStyleToNegativeShapes2 {
    //begin eventHandler
    testsAssignStyleToNegativeShapes2(sender, args) {
        if (args.selectionHighlightingInfo != null && args.isNegativeShape) {
            args.fill = "blue";
            args.stroke = "black";
            args.strokeThickness = 2;
            args.highlightingHandled = true;
        }
    }
    //end eventHandler
}
