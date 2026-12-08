//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using System;
using System.Windows.Media;
//end imports

public class MapShapeRoadCountryStyling
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.AssigningShapeStyleEventHandler
    public void MapShapeRoadCountryStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // highways (RoadType 1) and roads (RoadType 2) are drawn in the colour of the country they are
        // in, read from the Country field of the DBF file; every other record is left out of the map.
        // The event covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var roadType = Convert.ToDouble(record.Fields["RoadType"]);
        var country = record.Fields["Country"] as string;

        args.StrokeThickness = 2;
        if (roadType != 1 && roadType != 2)
        {
            args.Opacity = 0;
        }
        else if (country == "CAN")
        {
            args.Stroke = new SolidColorBrush(Color.FromArgb(230, 252, 32, 32));
            args.Opacity = 1;
        }
        else if (country == "USA")
        {
            args.Stroke = new SolidColorBrush(Color.FromArgb(230, 3, 121, 231));
            args.Opacity = 1;
        }
        else if (country == "MEX")
        {
            args.Stroke = new SolidColorBrush(Color.FromArgb(230, 14, 194, 14));
            args.Opacity = 1;
        }
        else
        {
            args.Opacity = 0;
        }
    }
    //end eventHandler
}
