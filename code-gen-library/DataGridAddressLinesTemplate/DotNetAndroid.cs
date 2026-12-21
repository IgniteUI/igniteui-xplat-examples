//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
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

        var panel = content.ChildCount > 0 ? content.GetChildAt(0) as LinearLayout : null;
        TextView line1;
        TextView line2;
        if (panel != null)
        {
            line1 = (TextView)panel.GetChildAt(0);
            line2 = (TextView)panel.GetChildAt(1);
        }
        else
        {
            panel = new LinearLayout(content.Context) { Orientation = Orientation.Vertical };
            panel.SetGravity(GravityFlags.CenterVertical);
            line1 = NewText(content.Context, Android.Graphics.Color.Argb(0xFF, 24, 29, 31));
            line2 = NewText(content.Context, Android.Graphics.Color.Argb(0xFF, 24, 29, 31));
            panel.AddView(line1);
            panel.AddView(line2);
            content.AddView(panel, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        }

        line1.Text = item.Street;
        line2.Text = item.City + ", " + item.Country;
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
