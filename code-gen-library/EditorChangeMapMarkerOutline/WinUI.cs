//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using System;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Markup;
//end imports

public class EditorChangeMapMarkerOutline
{
    //begin eventHandler
    //WinUI: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeMapMarkerOutline(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var brush = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), args.NewValue.ToString());
        var series = map.Series;
        for (var i = 0; i < series.Count; i++)
        {
            var markerSeries = series[i] as GeographicMarkerSeries;
            if (markerSeries != null)
            {
                markerSeries.MarkerOutline = brush;
            }
        }
    }
    //end eventHandler
}
