//begin template
//begin imports
using CoreGraphics;
using UIKit;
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
        var sparkline = content.Subviews.Length > 0 ? content.Subviews[0] as SparklineView : null;
        if (sparkline == null)
        {
            sparkline = new SparklineView();
            sparkline.DisplayType = SparklineDisplayType.Line;
            sparkline.ValueMemberPath = "Sold";
            sparkline.LabelMemberPath = "Week";
            sparkline.Brush = new SolidColorBrush(Color.FromArgb(255, 0x15, 0xBE, 0x06));
            // 70 high, centred in the cell, as the other heads place it.
            var height = System.Math.Min(70, content.Bounds.Height);
            sparkline.Frame = new CGRect(0, (content.Bounds.Height - height) / 2, content.Bounds.Width, height);
            sparkline.AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleTopMargin | UIViewAutoresizing.FlexibleBottomMargin;
            content.AddSubview(sparkline);
        }
        sparkline.ItemsSource = ((ProductWithHistory)args.CellInfo.RowItem).OrderHistory;
    };
    //end content
}
//end template
