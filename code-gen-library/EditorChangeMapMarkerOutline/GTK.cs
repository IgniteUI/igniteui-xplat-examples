//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using System;
using Infragistics.Core.Graphics;
//end imports

public class EditorChangeMapMarkerOutline
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeMapMarkerOutline(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        // The editor's value is a CSS colour name, which GDK parses as the XAML converters do.
        var rgba = new Gdk.RGBA();
        if (!rgba.Parse(args.NewValue.ToString()))
        {
            throw new ArgumentException("Not a colour: " + args.NewValue);
        }
        var brush = new SolidColorBrush(Color.FromArgb(
            (byte)Math.Round(rgba.Alpha * 255),
            (byte)Math.Round(rgba.Red * 255),
            (byte)Math.Round(rgba.Green * 255),
            (byte)Math.Round(rgba.Blue * 255)));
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
