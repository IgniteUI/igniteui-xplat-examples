//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAccessibilityNodeCancelAuto
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.AccessibilityNodeCreatingEventHandler
    public void TestsAccessibilityNodeCancelAuto(object sender, AccessibilityNodeCreatingEventArgs args)
    {
        if (args.Node != null && args.Node.Role == AccessibilityRole.Item)
        {
            args.Node.DescriptionText = "";
            args.CancelAuto = true;
        }
    }
    //end eventHandler
}
