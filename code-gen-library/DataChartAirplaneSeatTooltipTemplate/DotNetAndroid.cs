//begin template
//begin imports
using Infragistics.Controls.Charts;
using Android.Util;
using Android.Widget;
//end imports

public class DataChartAirplaneSeatTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler DataChartAirplaneSeatTooltipTemplate = (sender, args) =>
    {
        var view = args.CurrentView as TextView;
        if (view == null)
        {
            var context = ((Series)sender).SeriesViewer.Context;
            view = new TextView(context);
            var padding = (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 5, context.Resources.DisplayMetrics);
            view.SetPadding(padding, padding, padding, padding);
            args.CurrentView = view;
        }
        // A seat is identified by where it is and what it costs. The two things the plan is coloured by,
        // its cabin class and whether it is sold, are named here as well, so the colour under the pointer
        // can be read rather than guessed at from the legend.
        var item = (AirplaneSeatsItem)args.CurrentData.Item;
        view.Text = "Class: " + item.Class +
            "\nSeat: " + item.Seat +
            "\nPrice: $" + item.Price +
            "\nStatus: " + item.Status;
    };
    //end content
}
//end template
