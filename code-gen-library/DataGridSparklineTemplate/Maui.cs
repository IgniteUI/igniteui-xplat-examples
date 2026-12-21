//begin template
//begin imports
using Infragistics.Maui.Controls.Grids;
using Infragistics.Maui.Controls.Charts;
//end imports

public class DataGridSparklineTemplate
{
    //begin content
    // A template cell here is not a template but content the column asks for each time it shows a row: it hands
    // back the cell's content, holding the sparkline it was given the first time, to show the row's history.
    public TemplateCellUpdatingEventHandler DataGridSparklineTemplate = (sender, args) =>
    {
        var content = args.Content;
        var sparkline = content.Content as XamSparkline;
        if (sparkline == null)
        {
            sparkline = new XamSparkline();
            sparkline.HeightRequest = 70;
            sparkline.VerticalOptions = Microsoft.Maui.Controls.LayoutOptions.Center;
            sparkline.DisplayType = SparklineDisplayType.Line;
            sparkline.ValueMemberPath = "Sold";
            sparkline.LabelMemberPath = "Week";
            sparkline.Brush = new SolidColorBrush(Color.FromRgba(0x15, 0xBE, 0x06, 0xFF));
            content.Content = sparkline;
        }
        sparkline.ItemsSource = ((ProductWithHistory)args.CellInfo.RowItem).OrderHistory;
    };
    //end content
}
//end template
