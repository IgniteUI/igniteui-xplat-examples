//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridPerformancePercentCellUpdating
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformancePercentCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var value = System.Convert.ToDouble(args.CellInfo.Value);
        var priceShiftUp = value >= 0;
        var color = priceShiftUp ? Rgb(0x4E, 0xB8, 0x62) : Rgb(0xFF, 0x13, 0x4A);

        // The value with a coloured bar on its right edge, as the XAML heads' right-border Border draws it.
        var panel = content.Subviews.Length > 0 ? content.Subviews[0] as UIStackView : null;
        UILabel text;
        UIView edge;
        if (panel != null)
        {
            text = (UILabel)panel.ArrangedSubviews[1];
            edge = panel.ArrangedSubviews[2];
        }
        else
        {
            var spacer = new UIView();
            spacer.SetContentHuggingPriority(1, UILayoutConstraintAxis.Horizontal);
            text = NewText(UIColor.Black);
            edge = new UIView();
            edge.WidthAnchor.ConstraintEqualTo(4).Active = true;
            panel = new UIStackView(new UIView[] { spacer, text, edge })
            {
                Axis = UILayoutConstraintAxis.Horizontal,
                Alignment = UIStackViewAlignment.Center,
                Spacing = 5
            };
            edge.HeightAnchor.ConstraintEqualTo(text.HeightAnchor).Active = true;
            Fill(content, panel);
        }

        text.Text = value.ToString("F2") + "%";
        edge.BackgroundColor = color;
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
