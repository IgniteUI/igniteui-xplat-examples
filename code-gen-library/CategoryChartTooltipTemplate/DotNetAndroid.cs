//begin template
//begin imports
using Infragistics.Controls.Charts;
using Android.Text;
using Android.Text.Style;
using Android.Util;
using Android.Widget;
//end imports

public class CategoryChartTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the chart asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler CategoryChartTooltipTemplate = (sender, args) =>
    {
        var view = args.CurrentView as TextView;
        if (view == null)
        {
            var context = CodeGenHelper.GetDescription<CategoryChartView>("content").Context;
            view = new TextView(context);
            var padding = (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 5, context.Resources.DisplayMetrics);
            view.SetPadding(padding, padding, padding, padding);
            args.CurrentView = view;
        }
        // One view carries every line, the first of them in bold, as the other platforms stack them.
        var item = (MovieFranchiseRevenueItem)args.CurrentData.Item;
        var title = "Franchise: " + item.Franchise;
        var text = new SpannableString(title +
            "\nRevenue of All Movies: " + item.TotalRevenue +
            "\nHighest Grossing Movie: $" + item.HighestGrossing);
        text.SetSpan(new StyleSpan(Android.Graphics.TypefaceStyle.Bold), 0, title.Length, SpanTypes.ExclusiveExclusive);
        view.TextFormatted = text;
    };
    //end content
}
//end template
