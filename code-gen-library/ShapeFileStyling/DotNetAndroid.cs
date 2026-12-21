//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Charts;
using Infragistics.Core.Graphics;
//end imports

public class ShapeFileStyling
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.AssigningShapeStyleEventHandler
    public void ShapeFileStyling(object sender, AssigningShapeStyleEventArgs args)
    {
        // conditional styling based on the Continent field loaded from the DBF file. The event
        // covers a range of items rather than one, so the record is asked for by index.
        var record = args.GetItems(args.StartIndex, args.EndIndex)[0] as ShapefileRecord;
        var continent = record?.Fields["Continent"] as string;

        Color fill;
        if (continent == "Africa") {
            fill = Color.FromArgb((byte)(0xFF), (byte)(0xEC), (byte)(0xB9), (byte)(0x12));
        } else if (continent == "Asia") {
            fill = Color.FromArgb((byte)(0xFF), (byte)(0xE1), (byte)(0x1D), (byte)(0x1D));
        } else if (continent == "Europe") {
            fill = Color.FromArgb((byte)(0xFF), (byte)(0x28), (byte)(0x94), (byte)(0xEC));
        } else if (continent == "South America" || continent == "North America") {
            fill = Color.FromArgb((byte)(0xFF), (byte)(0x0C), (byte)(0xC3), (byte)(0x08));
        } else if (continent == "Australia") {
            fill = Color.FromArgb((byte)(0xFF), (byte)(0xB4), (byte)(0x2A), (byte)(0xE9));
        } else {
            fill = Colors.Gray;
        }
        args.Fill = new SolidColorBrush(fill);
        args.Stroke = new SolidColorBrush(Colors.Black);
    }
    //end eventHandler
}
