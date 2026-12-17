//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAccessibilityNodeOverrideDescription
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.AccessibilityNodeCreatingEventHandler
    public void TestsAccessibilityNodeOverrideDescription(object sender, AccessibilityNodeCreatingEventArgs args)
    {
        if (args.Node != null && args.Node.Role == AccessibilityRole.Item)
        {
            args.Node.DescriptionText = "custom override";
        }
    }
    //end eventHandler
}
