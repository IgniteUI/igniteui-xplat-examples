//begin template
//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Core.Graphics;
using Foundation;
using UIKit;
//end imports

public class DataChartProductionTooltipTemplate
{
    //begin content
    // A tooltip here is not a template but content the series asks for each time it shows one: it hands
    // back the view it was given last time, to fill with the hovered item.
    public ChartToolTipUpdatingEventHandler DataChartProductionTooltipTemplate = (sender, args) =>
    {
        var label = args.CurrentView as UILabel;
        if (label == null)
        {
            label = new UILabel();
            label.Lines = 0;
            args.CurrentView = label;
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
        var text = new NSMutableAttributedString(body);
        var titleRange = new NSRange(0, title.Length);
        var color = ((SolidColorBrush)((Series)sender).ActualBrush).Color;
        text.AddAttribute(UIStringAttributeKey.Font, UIFont.BoldSystemFontOfSize(label.Font.PointSize), titleRange);
        text.AddAttribute(UIStringAttributeKey.ForegroundColor, UIColor.FromRGBA(color.R, color.G, color.B, color.A), titleRange);
        label.AttributedText = text;
    };
    //end content
}
//end template
