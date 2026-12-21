//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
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
        var text = content.ChildCount > 0 ? content.GetChildAt(0) as TextView : null;
        if (text == null)
        {
            text = NewText(content.Context, Android.Graphics.Color.Argb(0xFF, 0x42, 0x86, 0xF4));
            text.PaintFlags |= PaintFlags.UnderlineText;
            text.Gravity = GravityFlags.Center;
            text.Click += (s, e) =>
            {
                var view = (TextView)s;
                var dial = new Android.Content.Intent(Android.Content.Intent.ActionDial, Android.Net.Uri.Parse("tel:" + view.Text));
                dial.AddFlags(Android.Content.ActivityFlags.NewTask);
                view.Context.StartActivity(dial);
            };
            content.AddView(text, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        }
        text.Text = phone;
    }

    private static TextView NewText(Android.Content.Context context, Android.Graphics.Color color)
    {
        var text = new TextView(context);
        text.SetTypeface(Typeface.Create("verdana", TypefaceStyle.Normal), TypefaceStyle.Normal);
        text.SetTextSize(ComplexUnitType.Sp, 13);
        text.SetTextColor(color);
        return text;
    }
    //end eventHandler
}
