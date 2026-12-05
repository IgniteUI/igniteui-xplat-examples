//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangePieChartMultiSliceExplosion
{
    //begin eventHandler
    public void EditorChangePieChartMultiSliceExplosion(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        // Turning multi-slice explosion off puts every slice back in, so that from then on a click
        // moves one slice out on its own. The slice click reads the row itself to know which applies.
        if (!(args.NewValue is bool b && b))
        {
            CodeGenHelper.GetDescription<IgbPieChart>("content").ExplodedSlices = new int[0];
        }
    }
    //end eventHandler
}
