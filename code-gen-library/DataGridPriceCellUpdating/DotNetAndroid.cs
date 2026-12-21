//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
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
        var color = priceShiftUp ? Android.Graphics.Color.Argb(0xFF, 0x4E, 0xB8, 0x62) : Android.Graphics.Color.Argb(0xFF, 0xFF, 0x13, 0x4A);
        var arrow = priceShiftUp ? "\u2191" : "\u2193";

        var panel = content.ChildCount > 0 ? content.GetChildAt(0) as LinearLayout : null;
        TextView priceText;
        TextView arrowText;
        if (panel != null)
        {
            priceText = (TextView)panel.GetChildAt(0);
            arrowText = (TextView)panel.GetChildAt(1);
        }
        else
        {
            panel = new LinearLayout(content.Context) { Orientation = Orientation.Horizontal };
            panel.SetGravity(GravityFlags.CenterVertical | GravityFlags.End);
            priceText = NewText(content.Context, color);
            arrowText = NewText(content.Context, color);
            arrowText.SetPadding((int)(2 * content.Resources.DisplayMetrics.Density), 0, 0, 0);
            panel.AddView(priceText);
            panel.AddView(arrowText);
            content.AddView(panel, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        }

        priceText.Text = "$" + System.Math.Round(System.Convert.ToDouble(args.CellInfo.Value), 2).ToString("F2");
        priceText.SetTextColor(color);
        arrowText.Text = arrow;
        arrowText.SetTextColor(color);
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
