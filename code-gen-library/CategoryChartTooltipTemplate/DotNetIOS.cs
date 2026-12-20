//begin template
//begin imports
using Infragistics.Controls.Charts;
using Foundation;
using UIKit;
//end imports

public class CategoryChartTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the chart asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler CategoryChartTooltipTemplate = (sender, args) =>
    {
        var label = args.CurrentView as UILabel;
        if (label == null)
        {
            label = new UILabel();
            label.Lines = 0;
            args.CurrentView = label;
        }
        // One label carries every line, the first of them in bold, as the other platforms stack them.
        var item = (MovieFranchiseRevenueItem)args.CurrentData.Item;
        var title = "Franchise: " + item.Franchise;
        var text = new NSMutableAttributedString(title +
            "\nRevenue of All Movies: " + item.TotalRevenue +
            "\nHighest Grossing Movie: $" + item.HighestGrossing);
        text.AddAttribute(UIStringAttributeKey.Font, UIFont.BoldSystemFontOfSize(label.Font.PointSize), new NSRange(0, title.Length));
        label.AttributedText = text;
    };
    //end content
}
//end template
