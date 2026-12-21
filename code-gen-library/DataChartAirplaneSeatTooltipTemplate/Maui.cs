//begin template
//begin imports
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;
//end imports

public class DataChartAirplaneSeatTooltipTemplate
{
    //begin content
    // A seat is identified by where it is and what it costs. The two things the plan is coloured by,
    // its cabin class and whether it is sold, are named here as well, so the colour under the pointer
    // can be read rather than guessed at from the legend. Each line is bound to the hovered item.
    public DataTemplate DataChartAirplaneSeatTooltipTemplate = new DataTemplate(() =>
    {
        var content = new VerticalStackLayout() { Padding = new Microsoft.Maui.Thickness(5) };
        var seatClass = new Label();
        seatClass.SetBinding(Label.TextProperty, new Binding("Item.Class", stringFormat: "Class: {0}"));
        content.Add(seatClass);
        var seat = new Label();
        seat.SetBinding(Label.TextProperty, new Binding("Item.Seat", stringFormat: "Seat: {0}"));
        content.Add(seat);
        var price = new Label();
        price.SetBinding(Label.TextProperty, new Binding("Item.Price", stringFormat: "Price: ${0}"));
        content.Add(price);
        var status = new Label();
        status.SetBinding(Label.TextProperty, new Binding("Item.Status", stringFormat: "Status: {0}"));
        content.Add(status);
        return content;
    });
    //end content
}
//end template
