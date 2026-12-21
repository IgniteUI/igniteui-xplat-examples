//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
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
        var color = priceShiftUp ? Android.Graphics.Color.Argb(0xFF, 0x4E, 0xB8, 0x62) : Android.Graphics.Color.Argb(0xFF, 0xFF, 0x13, 0x4A);
        var density = content.Resources.DisplayMetrics.Density;

        // The value with a coloured bar on its right edge, as the XAML heads' right-border Border draws it.
        var panel = content.ChildCount > 0 ? content.GetChildAt(0) as LinearLayout : null;
        TextView text;
        View edge;
        if (panel != null)
        {
            text = (TextView)panel.GetChildAt(0);
            edge = panel.GetChildAt(1);
        }
        else
        {
            panel = new LinearLayout(content.Context) { Orientation = Orientation.Horizontal };
            panel.SetGravity(GravityFlags.CenterVertical | GravityFlags.End);
            text = NewText(content.Context, Android.Graphics.Color.Black);
            edge = new View(content.Context);
            var textParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent);
            textParams.RightMargin = (int)(5 * density);
            panel.AddView(text, textParams);
            panel.AddView(edge, new LinearLayout.LayoutParams((int)(4 * density), ViewGroup.LayoutParams.MatchParent));
            content.AddView(panel, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, GravityFlags.CenterVertical | GravityFlags.End));
        }

        text.Text = value.ToString("F2") + "%";
        edge.SetBackgroundColor(color);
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
