//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridPriceCellUpdating
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPriceCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = args.CellInfo.RowItem as PortfolioDataItem;
        if (item == null) return;

        var priceShiftUp = item.Change >= 0;
        var color = priceShiftUp ? Rgb(0x4E, 0xB8, 0x62) : Rgb(0xFF, 0x13, 0x4A);
        var arrow = priceShiftUp ? "\u2191" : "\u2193";

        var label = content.Subviews.Length > 0 ? content.Subviews[0] as UILabel : null;
        if (label == null)
        {
            label = NewText(color);
            label.TextAlignment = UITextAlignment.Right;
            Fill(content, label);
        }

        // The price and its arrow, in one right-aligned line.
        label.Text = "$" + System.Math.Round(System.Convert.ToDouble(args.CellInfo.Value), 2).ToString("F2") + " " + arrow;
        label.TextColor = color;
    }

    private static UILabel NewText(UIColor color)
    {
        return new UILabel
        {
            Font = UIFont.FromName("Verdana", 13) ?? UIFont.SystemFontOfSize(13),
            TextColor = color
        };
    }

    // Content placed in the cell fills it and follows its size.
    private static void Fill(UIView content, UIView view)
    {
        view.Frame = content.Bounds;
        view.AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight;
        content.AddSubview(view);
    }

    private static UIColor Rgb(int r, int g, int b)
    {
        return UIColor.FromRGB(r, g, b);
    }
    //end eventHandler
}
