//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridPhoneLinkTemplate
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPhoneLinkTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var phone = item.Phone;

        // An underlined link-coloured number that dials when tapped, as the XAML heads' hyperlink does.
        var label = content.Subviews.Length > 0 ? content.Subviews[0] as UILabel : null;
        if (label == null)
        {
            label = NewText(Rgb(0x42, 0x86, 0xF4));
            label.TextAlignment = UITextAlignment.Center;
            label.UserInteractionEnabled = true;
            label.AddGestureRecognizer(new UITapGestureRecognizer((UITapGestureRecognizer tap) =>
            {
                var number = ((UILabel)tap.View).Text;
                UIApplication.SharedApplication.OpenUrl(new NSUrl("tel:" + number), new UIApplicationOpenUrlOptions(), null);
            }));
            Fill(content, label);
        }
        label.AttributedText = new NSAttributedString(phone, new UIStringAttributes
        {
            UnderlineStyle = NSUnderlineStyle.Single,
            ForegroundColor = Rgb(0x42, 0x86, 0xF4),
            Font = label.Font
        });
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
