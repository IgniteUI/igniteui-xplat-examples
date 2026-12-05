//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class EditorChangeMapMarkerCollisionAvoidance
{
    //begin eventHandler
    public void EditorChangeMapMarkerCollisionAvoidance(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var collisionAvoidance = (CollisionAvoidanceType)Enum.Parse(typeof(CollisionAvoidanceType), args.NewValue.ToString());
        var series = map.ActualSeries;
        for (var i = 0; i < series.Count; i++)
        {
            var symbolSeries = series[i] as IgbGeographicSymbolSeries;
            if (symbolSeries != null)
            {
                symbolSeries.MarkerCollisionAvoidance = collisionAvoidance;
            }
        }
    }
    //end eventHandler
}
