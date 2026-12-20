//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports

public class EditorChangeReplayTransitionInDomain
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeReplayTransitionInDomain(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // The editor has already written the new value onto the chart; replaying is what makes the
        // change visible, since a transition only shows while it is running.
        var chart = CodeGenHelper.GetDescription<XamDomainChart>("content");
        chart.ReplayTransitionIn();
    }
    //end eventHandler
}
