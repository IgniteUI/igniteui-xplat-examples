//begin imports
using IgniteUI.Blazor.Controls;
using System.Collections.Generic;
//end imports

public class PieChartExplosionSliceClick
{
    //begin eventHandler
    public void PieChartExplosionSliceClick(IgbSliceClickEventArgs args)
    {
        // Explosion is state the chart keeps for each slice, so a click toggles what the slice
        // already has. While the "Allow Multi-Slice Explosion" row is unchecked, the others go back
        // in first, so the clicked slice is the only one out. The click arrives here after the chart
        // has finished with it, so the chart is told which slices are out rather than the click's
        // arguments being changed.
        var chart = CodeGenHelper.GetDescription<IgbPieChart>("content");
        var exploded = new List<int>(chart.ExplodedSlices ?? new int[0]);
        var explode = !exploded.Contains(args.Index);
        if (!(CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("MultiSliceExplosionEditor").PrimitiveValue is bool multiple && multiple))
        {
            exploded.Clear();
        }
        exploded.Remove(args.Index);
        if (explode)
        {
            exploded.Add(args.Index);
        }
        chart.ExplodedSlices = exploded.ToArray();
    }
    //end eventHandler
}
