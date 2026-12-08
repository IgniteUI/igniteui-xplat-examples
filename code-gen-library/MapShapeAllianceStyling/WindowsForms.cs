//begin imports
using System.Drawing;
using Infragistics.Win.DataVisualization;
//end imports

public class MapShapeAllianceStyling
{
    //begin eventHandler
    //WindowsForms: Infragistics.Win.DataVisualization.AssigningShapeStyleEventHandler
    public void MapShapeAllianceStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // each country is coloured by the alliance it belongs to, read from the Alliance field of the
        // DBF file. The event covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var alliance = record.Fields["Alliance"] as string;

        Color fill;
        if (alliance == "NATO")
        {
            fill = Color.FromArgb(32, 146, 252);
        }
        else if (alliance == "SCO")
        {
            fill = Color.FromArgb(252, 32, 32);
        }
        else if (alliance == "ARAB LEAGUE")
        {
            fill = Color.FromArgb(14, 194, 14);
        }
        else
        {
            fill = Color.FromArgb(146, 146, 146);
        }
        args.Fill = new SolidColorBrush(fill);
        args.Stroke = new SolidColorBrush(Color.Black);
    }
    //end eventHandler
}
