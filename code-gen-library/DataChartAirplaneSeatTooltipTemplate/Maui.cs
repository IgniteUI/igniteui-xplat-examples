//begin template
//begin imports
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;
//end imports

public class DataChartAirplaneSeatTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler DataChartAirplaneSeatTooltipTemplate = (sender, args) =>
    {
        var content = args.CurrentView as VerticalStackLayout;
        if (content == null)
        {
            content = new VerticalStackLayout();
            content.Padding = new Microsoft.Maui.Thickness(5);
            for (int i = 0; i < 4; i++)
            {
                content.Add(new Label());
            }
            args.CurrentView = content;
        }
        // A seat is identified by where it is and what it costs. The two things the plan is coloured by,
        // its cabin class and whether it is sold, are named here as well, so the colour under the pointer
        // can be read rather than guessed at from the legend.
        var item = (AirplaneSeatsItem)args.CurrentData.Item;
        var lines = content.Children;
        ((Label)lines[0]).Text = "Class: " + item.Class;
        ((Label)lines[1]).Text = "Seat: " + item.Seat;
        ((Label)lines[2]).Text = "Price: $" + item.Price;
        ((Label)lines[3]).Text = "Status: " + item.Status;
    };
    //end content
}
//end template
