//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class ShapeFileStyling
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.AssigningShapeStyleEventHandler
    public void ShapeFileStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // conditional styling based on the Continent field loaded from the DBF file. The event
        // covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var continent = record?.Fields["Continent"] as string;

        Color fill;
        if (continent == "Africa") {
            fill = Color.FromRgba((int)(0xEC), (int)(0xB9), (int)(0x12), (int)(0xFF));
        } else if (continent == "Asia") {
            fill = Color.FromRgba((int)(0xE1), (int)(0x1D), (int)(0x1D), (int)(0xFF));
        } else if (continent == "Europe") {
            fill = Color.FromRgba((int)(0x28), (int)(0x94), (int)(0xEC), (int)(0xFF));
        } else if (continent == "South America" || continent == "North America") {
            fill = Color.FromRgba((int)(0x0C), (int)(0xC3), (int)(0x08), (int)(0xFF));
        } else if (continent == "Australia") {
            fill = Color.FromRgba((int)(0xB4), (int)(0x2A), (int)(0xE9), (int)(0xFF));
        } else {
            fill = Colors.Gray;
        }
        args.Fill = new SolidColorBrush(fill);
        args.Stroke = new SolidColorBrush(Colors.Black);
    }
    //end eventHandler
}
