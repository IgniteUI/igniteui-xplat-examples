//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports



public class EditorButtonReplayTransitionIn
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void EditorButtonReplayTransitionIn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var series = CodeGenHelper.GetDescription<XamDataChart>("content").Series;
        for (var i = 0; i < series.Count; i++)
        {
            series[i].ReplayTransitionIn();
        }
    }
    //end eventHandler
}
