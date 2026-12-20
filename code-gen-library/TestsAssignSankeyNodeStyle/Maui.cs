//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAssignSankeyNodeStyle
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.AssigningFlowStyleEventHandler
    public void TestsAssignSankeyNodeStyle(object sender, AssigningFlowStyleEventArgs args)
    {
        // Recolor the first flow node (Order 0 = node A) to purple via the AssigningStyle event.
        if (args.StartIndex == 0)
        {
            args.Fill = new SolidColorBrush(Colors.Purple);
        }
    }
    //end eventHandler
}
