//begin template
//begin imports
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;
//end imports

public class DataChartProductionTooltipTemplate
{
    //begin content
    // Every fuel is listed whichever column is hovered, so the reader sees the country's whole mix.
    // Which series is hovered is carried by the title, drawn in that series' own brush. One label
    // carries every line, bound to the hovered item.
    public DataTemplate DataChartProductionTooltipTemplate = new DataTemplate(() =>
    {
        var title = new Span() { FontAttributes = FontAttributes.Bold };
        title.SetBinding(Span.TextProperty, new Binding("Item.Country", stringFormat: "{0} Production"));
        var text = new FormattedString();
        text.Spans.Add(title);
        AddProductionLine(text, "Coal", "Item.Coal");
        AddProductionLine(text, "Hydro", "Item.Hydro");
        AddProductionLine(text, "Nuclear", "Item.Nuclear");
        AddProductionLine(text, "Gas", "Item.Gas");
        AddProductionLine(text, "Oil", "Item.Oil");

        var label = new Label() { Padding = new Microsoft.Maui.Thickness(5), FormattedText = text };
        label.BindingContextChanged += (sender, args) =>
        {
            var context = label.BindingContext as Infragistics.Maui.Controls.DataContext;
            var brush = context == null ? null : context.ActualItemBrush as Infragistics.Maui.SolidColorBrush;
            if (brush != null)
            {
                title.TextColor = brush.Color;
            }
        };
        return label;
    });
    //end content

    //begin supportingMethods
    private static void AddProductionLine(FormattedString text, string fuel, string path)
    {
        text.Spans.Add(new Span() { Text = "\n" + fuel + ": " });
        var value = new Span();
        value.SetBinding(Span.TextProperty, new Binding(path));
        text.Spans.Add(value);
    }
    //end supportingMethods
}
//end template
