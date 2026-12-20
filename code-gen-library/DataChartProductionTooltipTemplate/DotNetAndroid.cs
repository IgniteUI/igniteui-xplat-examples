//begin template
//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Core.Graphics;
using Android.Text;
using Android.Text.Style;
using Android.Util;
using Android.Widget;
//end imports

public class DataChartProductionTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler DataChartProductionTooltipTemplate = (sender, args) =>
    {
        var series = (Series)sender;
        var view = args.CurrentView as TextView;
        if (view == null)
        {
            var context = series.SeriesViewer.Context;
            view = new TextView(context);
            var padding = (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 5, context.Resources.DisplayMetrics);
            view.SetPadding(padding, padding, padding, padding);
            args.CurrentView = view;
        }
        var item = (EnergyProductionByCountryItem)args.CurrentData.Item;

        // Every fuel is listed whichever column is hovered, so the reader sees the country's whole mix.
        // Which series is hovered is carried by the title, drawn in that series' own brush.
        var title = item.Country + " Production";
        var body = title;
        body += "\nCoal: " + item.Coal;
        body += "\nHydro: " + item.Hydro;
        body += "\nNuclear: " + item.Nuclear;
        body += "\nGas: " + item.Gas;
        body += "\nOil: " + item.Oil;
        var text = new SpannableString(body);
        var color = ((SolidColorBrush)series.ActualBrush).Color;
        text.SetSpan(new StyleSpan(Android.Graphics.TypefaceStyle.Bold), 0, title.Length, SpanTypes.ExclusiveExclusive);
        text.SetSpan(new ForegroundColorSpan(Android.Graphics.Color.Argb(color.A, color.R, color.G, color.B)), 0, title.Length, SpanTypes.ExclusiveExclusive);
        view.TextFormatted = text;
    };
    //end content
}
//end template
