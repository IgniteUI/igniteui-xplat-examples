//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Charts;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
//end imports

public class MapShapeAllianceStyling
{
    //begin eventHandler
    //WinUI: Infragistics.Controls.Charts.AssigningShapeStyleEventHandler
    public void MapShapeAllianceStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // each country is coloured by the alliance it belongs to, read from the Alliance field of the
        // DBF file. The event covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var alliance = record?.Fields["Alliance"] as string;

        Color fill;
        if (alliance == "NATO") {
            fill = Color.FromArgb(0xFF, 32, 146, 252);
        } else if (alliance == "SCO") {
            fill = Color.FromArgb(0xFF, 252, 32, 32);
        } else if (alliance == "ARAB LEAGUE") {
            fill = Color.FromArgb(0xFF, 14, 194, 14);
        } else {
            fill = Color.FromArgb(0xFF, 146, 146, 146);
        }
        args.Fill = new SolidColorBrush(fill);
        args.Stroke = new SolidColorBrush(Colors.Black);
    }
    //end eventHandler
}
