//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
//end imports

public class PieChartExplosionSliceClick
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.SliceClickEventHandler
    public void PieChartExplosionSliceClick(object sender, SliceClickEventArgs e)
    {
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out.
        var explode = !e.IsExploded;
        if (!(CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("MultiSliceExplosionEditor").PrimitiveValue is bool multiple && multiple))
        {
            CodeGenHelper.GetDescription<XamPieChart>("content").ExplodedSlices.Clear();
        }
        e.IsExploded = explode;
    }
    //end eventHandler
}
