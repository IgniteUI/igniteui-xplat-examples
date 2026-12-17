//begin imports
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAssignStyleToSelectedMarkers
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.AssigningCategoryMarkerStyleEventHandler
    public void TestsAssignStyleToSelectedMarkers(object sender, AssigningCategoryMarkerStyleEventArgs args)
    {
		
            if (args.SelectionHighlightingInfo != null)
            {
                args.Fill = new SolidColorBrush(Colors.Blue);
                args.Stroke = new SolidColorBrush(Colors.Black);
                args.HighlightingHandled = true;
            }
    }
    //end eventHandler
}