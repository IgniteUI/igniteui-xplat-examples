//begin template
//begin imports
using Infragistics.Controls.Charts;
using UIKit;
//end imports

public class DataChartAirplaneSeatTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler DataChartAirplaneSeatTooltipTemplate = (sender, args) =>
    {
        var label = args.CurrentView as UILabel;
        if (label == null)
        {
            label = new UILabel();
            label.Lines = 0;
            args.CurrentView = label;
        }
        // A seat is identified by where it is and what it costs. The two things the plan is coloured by,
        // its cabin class and whether it is sold, are named here as well, so the colour under the pointer
        // can be read rather than guessed at from the legend.
        var item = (AirplaneSeatsItem)args.CurrentData.Item;
        label.Text = "Class: " + item.Class +
            "\nSeat: " + item.Seat +
            "\nPrice: $" + item.Price +
            "\nStatus: " + item.Status;
    };
    //end content
}
//end template
