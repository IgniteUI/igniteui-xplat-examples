//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridAddressLinesTemplate
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridAddressLinesTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;

        var panel = content.Subviews.Length > 0 ? content.Subviews[0] as UIStackView : null;
        UILabel line1;
        UILabel line2;
        if (panel != null)
        {
            line1 = (UILabel)panel.ArrangedSubviews[0];
            line2 = (UILabel)panel.ArrangedSubviews[1];
        }
        else
        {
            line1 = NewText(Rgb(24, 29, 31));
            line2 = NewText(Rgb(24, 29, 31));
            panel = new UIStackView(new UIView[] { line1, line2 })
            {
                Axis = UILayoutConstraintAxis.Vertical,
                Alignment = UIStackViewAlignment.Leading,
                Distribution = UIStackViewDistribution.EqualCentering
            };
            Fill(content, panel);
        }

        line1.Text = item.Street;
        line2.Text = item.City + ", " + item.Country;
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
