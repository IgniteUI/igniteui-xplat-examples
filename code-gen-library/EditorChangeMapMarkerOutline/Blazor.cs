//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class EditorChangeMapMarkerOutline
{
    //begin eventHandler
    public void EditorChangeMapMarkerOutline(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var brush = args.NewValue.ToString();
        var series = map.ActualSeries;
        for (var i = 0; i < series.Count; i++)
        {
            var markerSeries = series[i] as IgbGeographicMarkerSeries;
            if (markerSeries != null)
            {
                markerSeries.MarkerOutline = brush;
            }
        }
    }
    //end eventHandler
}
