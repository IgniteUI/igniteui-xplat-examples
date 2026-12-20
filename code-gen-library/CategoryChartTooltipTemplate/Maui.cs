//begin template
//begin imports
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;
//end imports

public class CategoryChartTooltipTemplate
{
    //begin content
    // One label carries every line, the first of them in bold, bound to the hovered item.
    public DataTemplate CategoryChartTooltipTemplate = new DataTemplate(() =>
    {
        var text = new FormattedString();
        var franchise = new Span() { FontAttributes = FontAttributes.Bold };
        franchise.SetBinding(Span.TextProperty, new Binding("Item.Franchise", stringFormat: "Franchise: {0}"));
        text.Spans.Add(franchise);
        var revenue = new Span();
        revenue.SetBinding(Span.TextProperty, new Binding("Item.TotalRevenue", stringFormat: "\nRevenue of All Movies: {0}"));
        text.Spans.Add(revenue);
        var highest = new Span();
        highest.SetBinding(Span.TextProperty, new Binding("Item.HighestGrossing", stringFormat: "\nHighest Grossing Movie: ${0}"));
        text.Spans.Add(highest);
        return new Label() { Padding = new Microsoft.Maui.Thickness(5), FormattedText = text };
    });
    //end content
}
//end template
