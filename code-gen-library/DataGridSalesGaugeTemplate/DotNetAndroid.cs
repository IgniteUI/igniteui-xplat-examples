//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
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
        var density = content.Resources.DisplayMetrics.Density;

        var panel = content.ChildCount > 0 ? content.GetChildAt(0) as LinearLayout : null;
        View gaugeBar;
        View gaugeRest;
        TextView gaugeValue;
        if (panel != null)
        {
            var bars = (LinearLayout)((FrameLayout)panel.GetChildAt(0)).GetChildAt(1);
            gaugeBar = bars.GetChildAt(0);
            gaugeRest = bars.GetChildAt(1);
            gaugeValue = (TextView)panel.GetChildAt(1);
        }
        else
        {
            panel = new LinearLayout(content.Context) { Orientation = Orientation.Vertical };
            panel.SetGravity(GravityFlags.CenterVertical);
            panel.SetPadding((int)(16 * density), 0, (int)(16 * density), 0);

            // The bar is a share of the track's width: a weighted child beside the rest of the track.
            var track = new FrameLayout(content.Context);
            var trackLine = new View(content.Context);
            trackLine.SetBackgroundColor(Android.Graphics.Color.Argb(0xFF, 0xDD, 0xDD, 0xDD));
            track.AddView(trackLine, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, (int)(4 * density), GravityFlags.CenterVertical));
            var bars = new LinearLayout(content.Context) { Orientation = Orientation.Horizontal };
            gaugeBar = new View(content.Context);
            gaugeRest = new View(content.Context);
            bars.AddView(gaugeBar, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MatchParent, 0f));
            bars.AddView(gaugeRest, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MatchParent, 1f));
            track.AddView(bars, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
            var trackParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, (int)(6 * density));
            trackParams.TopMargin = (int)(8 * density);
            panel.AddView(track, trackParams);

            gaugeValue = NewText(content.Context, Android.Graphics.Color.Black);
            gaugeValue.Gravity = GravityFlags.CenterHorizontal;
            var valueParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            valueParams.TopMargin = (int)(2 * density);
            panel.AddView(gaugeValue, valueParams);
            content.AddView(panel, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        }

        Android.Graphics.Color active;
        if (sales < 400000) active = Android.Graphics.Color.Argb(0xFF, 211, 17, 3);
        else if (sales < 650000) active = Android.Graphics.Color.Orange;
        else active = Android.Graphics.Color.Argb(0xFF, 21, 190, 6);

        gaugeValue.SetTextColor(active);
        gaugeBar.SetBackgroundColor(active);

        var gaugeFraction = (float)System.Math.Min(1.0, sales / 990000.0);
        ((LinearLayout.LayoutParams)gaugeBar.LayoutParameters).Weight = gaugeFraction;
        ((LinearLayout.LayoutParams)gaugeRest.LayoutParameters).Weight = 1f - gaugeFraction;
        gaugeBar.RequestLayout();

        gaugeValue.Text = "$" + (sales / 1000) + ",000";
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
