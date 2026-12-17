//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAccessibilityNodeAddAction
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.AccessibilityNodeCreatingEventHandler
    public void TestsAccessibilityNodeAddAction(object sender, AccessibilityNodeCreatingEventArgs args)
    {
        if (args.Node != null && args.Node.Role == AccessibilityRole.Item)
        {
            if (args.Node.Actions == null)
            {
                args.Node.Actions = new AccessibilityActionCollection();
            }
            args.Node.Actions.Add(new AccessibilityAction() { Name = "Activate" });
        }
    }
    //end eventHandler
}
