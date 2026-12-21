//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports

public class EditorButtonChartPanRight
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonChartPanRight(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        // The window's position is read-only here, so the window rectangle it is a shortcut to is
        // what moves. Taken as it stands rather than named, since the type it is differs by platform.
        var rect = chart.ActualWindowRect;
        rect.X += 0.05;
        chart.WindowRect = rect;
    }
    //end eventHandler
}
