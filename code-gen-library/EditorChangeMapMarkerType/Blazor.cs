//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

public class EditorChangeMapMarkerType
{
    //begin eventHandler
    public void EditorChangeMapMarkerType(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var markerTypeVal = (MarkerType)Enum.Parse(typeof(MarkerType), args.NewValue.ToString());
        var series = map.ActualSeries;
        for (var i = 0; i < series.Count; i++)
        {
            var markerSeries = series[i] as IgbGeographicMarkerSeries;
            if (markerSeries != null)
            {
                markerSeries.MarkerType = markerTypeVal;
            }
        }
    }
    //end eventHandler
}
