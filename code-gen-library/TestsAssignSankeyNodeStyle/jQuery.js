//begin imports
//end imports

// The chart widget's assigningStyle event: its arguments are an object whose fill the widget reads
// back once the handler returns.
class TestsAssignSankeyNodeStyle {
    //begin eventHandler
    testsAssignSankeyNodeStyle(sender, args) {
        // Recolor the first flow node (Order 0 = node A) to purple via the AssigningStyle event.
        if (args.startIndex == 0) {
            args.fill = "purple";
        }
    }
    //end eventHandler
}
