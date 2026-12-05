//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class EditorChangePieChartMultiSliceExplosion
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangePieChartMultiSliceExplosion(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (!(args.NewValue is bool b && b))
        {
            CodeGenHelper.GetDescription<XamPieChart>("content").ExplodedSlices.Clear();
        }
    }
    //end eventHandler
}
