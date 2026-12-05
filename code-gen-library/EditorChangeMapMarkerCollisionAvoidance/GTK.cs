//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using System;
//end imports

public class EditorChangeMapMarkerCollisionAvoidance
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeMapMarkerCollisionAvoidance(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var collisionAvoidance = (CollisionAvoidanceType)Enum.Parse(typeof(CollisionAvoidanceType), args.NewValue.ToString());
        var series = map.Series;
        for (var i = 0; i < series.Count; i++)
        {
            var symbolSeries = series[i] as GeographicSymbolSeries;
            if (symbolSeries != null)
            {
                symbolSeries.MarkerCollisionAvoidance = collisionAvoidance;
            }
        }
    }
    //end eventHandler
}
