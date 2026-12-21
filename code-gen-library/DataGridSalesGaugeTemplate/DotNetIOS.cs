//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridSalesGaugeTemplate
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridSalesGaugeTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var sales = item.Sales;

        var panel = content.Subviews.Length > 0 ? content.Subviews[0] as UIStackView : null;
        UIView track;
        UIView gaugeBar;
        UILabel gaugeValue;
        if (panel != null)
        {
            track = panel.ArrangedSubviews[0];
            gaugeBar = track.Subviews[1];
            gaugeValue = (UILabel)panel.ArrangedSubviews[1];
        }
        else
        {
            track = new UIView();
            track.HeightAnchor.ConstraintEqualTo(6).Active = true;
            var trackLine = new UIView { BackgroundColor = Rgb(0xDD, 0xDD, 0xDD), TranslatesAutoresizingMaskIntoConstraints = false };
            gaugeBar = new UIView { TranslatesAutoresizingMaskIntoConstraints = false };
            track.AddSubview(trackLine);
            track.AddSubview(gaugeBar);
            trackLine.LeadingAnchor.ConstraintEqualTo(track.LeadingAnchor).Active = true;
            trackLine.TrailingAnchor.ConstraintEqualTo(track.TrailingAnchor).Active = true;
            trackLine.CenterYAnchor.ConstraintEqualTo(track.CenterYAnchor).Active = true;
            trackLine.HeightAnchor.ConstraintEqualTo(4).Active = true;
            gaugeBar.LeadingAnchor.ConstraintEqualTo(track.LeadingAnchor).Active = true;
            gaugeBar.TopAnchor.ConstraintEqualTo(track.TopAnchor).Active = true;
            gaugeBar.BottomAnchor.ConstraintEqualTo(track.BottomAnchor).Active = true;

            gaugeValue = NewText(UIColor.Black);
            gaugeValue.TextAlignment = UITextAlignment.Center;

            panel = new UIStackView(new UIView[] { track, gaugeValue })
            {
                Axis = UILayoutConstraintAxis.Vertical,
                Spacing = 2,
                LayoutMarginsRelativeArrangement = true,
                LayoutMargins = new UIEdgeInsets(8, 16, 0, 16),
                Distribution = UIStackViewDistribution.Fill
            };
            Fill(content, panel);
        }

        UIColor active;
        if (sales < 400000) active = Rgb(211, 17, 3);
        else if (sales < 650000) active = UIColor.Orange;
        else active = Rgb(21, 190, 6);

        gaugeValue.TextColor = active;
        gaugeBar.BackgroundColor = active;

        // The bar is a share of the track's width: its width constraint is replaced with the row's share.
        var gaugeFraction = (nfloat)System.Math.Min(1.0, sales / 990000.0);
        foreach (var constraint in track.Constraints)
        {
            if (constraint.FirstItem == gaugeBar && constraint.FirstAttribute == NSLayoutAttribute.Width)
            {
                constraint.Active = false;
            }
        }
        gaugeBar.WidthAnchor.ConstraintEqualTo(track.WidthAnchor, gaugeFraction).Active = true;

        gaugeValue.Text = "$" + (sales / 1000) + ",000";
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
