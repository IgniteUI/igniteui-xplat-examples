//begin template
//begin imports
using Android.Views;
using Android.Widget;
using Infragistics.Controls.Grids;
using Infragistics.Controls.Charts;
using Infragistics.Core.Graphics;
//end imports

public class DataGridSparklineTemplate
{
    //begin content
    // A template cell here is not a template but content the column asks for each time it shows a row: it hands
    // back the cell's content, holding the sparkline it was given the first time, to show the row's history.
    public TemplateCellUpdatingEventHandler DataGridSparklineTemplate = (sender, args) =>
    {
        var content = args.Content;
        var sparkline = content.ChildCount > 0 ? content.GetChildAt(0) as SparklineView : null;
        if (sparkline == null)
        {
            sparkline = new SparklineView(content.Context);
            sparkline.DisplayType = SparklineDisplayType.Line;
            sparkline.ValueMemberPath = "Sold";
            sparkline.LabelMemberPath = "Week";
            sparkline.Brush = new SolidColorBrush(Color.FromArgb(255, 0x15, 0xBE, 0x06));
            var height = (int)(70 * content.Resources.DisplayMetrics.Density);
            content.AddView(sparkline, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, height, GravityFlags.CenterVertical));
        }
        sparkline.ItemsSource = ((ProductWithHistory)args.CellInfo.RowItem).OrderHistory;
    };
    //end content
}
//end template
