//begin imports
using Infragistics.Controls.Charts;
using System.Windows;
//end imports

public class CategoryChartMarkerTemplateSeriesAdded
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.ChartSeriesEventHandler
    public void CategoryChartMarkerTemplateSeriesAdded(object sender, ChartSeriesEventArgs args)
    {
        // A category chart makes a series per column it is given, so there is no series in the
        // definition to hang a marker template on. The chart says when it has made one, and this is
        // where each gets its template: the value its point stands for, as a percentage, beside a
        // white dot with a dark outline -- above the dot, or below it where the change is negative,
        // pointing the same way as the column.
        //
        // The template is made per series, so its labels bind straight to the column that series
        // draws. Each label's format has a section for positive, negative and zero values, and leaves
        // the sections that are not its side empty: the label above shows zero and positive changes,
        // the one below negative changes. Both are always laid out, so the dot stays at the centre of
        // the marker and therefore on the point.
        var series = args.Series as AnchoredCategorySeries;
        if (series == null || string.IsNullOrEmpty(series.ValueMemberPath))
        {
            return;
        }
        var valuePath = "Item." + series.ValueMemberPath;

        var above = new FrameworkElementFactory(typeof(System.Windows.Controls.TextBlock));
        above.SetValue(System.Windows.Controls.TextBlock.FontFamilyProperty, new System.Windows.Media.FontFamily("Verdana"));
        above.SetValue(System.Windows.Controls.TextBlock.FontSizeProperty, 11.0);
        above.SetValue(System.Windows.Controls.TextBlock.ForegroundProperty, System.Windows.Media.Brushes.Black);
        above.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        above.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 0, 0, 2));
        above.SetBinding(System.Windows.Controls.TextBlock.TextProperty,
            new System.Windows.Data.Binding(valuePath) { StringFormat = "{0:0'%';'';0'%'}" });

        var dot = new FrameworkElementFactory(typeof(System.Windows.Shapes.Ellipse));
        dot.SetValue(FrameworkElement.WidthProperty, 12.0);
        dot.SetValue(FrameworkElement.HeightProperty, 12.0);
        dot.SetValue(System.Windows.Shapes.Shape.FillProperty, System.Windows.Media.Brushes.White);
        dot.SetValue(System.Windows.Shapes.Shape.StrokeProperty, System.Windows.Media.Brushes.Black);
        dot.SetValue(System.Windows.Shapes.Shape.StrokeThicknessProperty, 1.0);
        dot.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);

        var below = new FrameworkElementFactory(typeof(System.Windows.Controls.TextBlock));
        below.SetValue(System.Windows.Controls.TextBlock.FontFamilyProperty, new System.Windows.Media.FontFamily("Verdana"));
        below.SetValue(System.Windows.Controls.TextBlock.FontSizeProperty, 11.0);
        below.SetValue(System.Windows.Controls.TextBlock.ForegroundProperty, System.Windows.Media.Brushes.Black);
        below.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        below.SetValue(FrameworkElement.MarginProperty, new Thickness(0, 2, 0, 0));
        below.SetBinding(System.Windows.Controls.TextBlock.TextProperty,
            new System.Windows.Data.Binding(valuePath) { StringFormat = "{0:'';-0'%';''}" });

        var marker = new FrameworkElementFactory(typeof(System.Windows.Controls.StackPanel));
        marker.SetValue(System.Windows.Controls.StackPanel.OrientationProperty, System.Windows.Controls.Orientation.Vertical);
        marker.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        marker.AppendChild(above);
        marker.AppendChild(dot);
        marker.AppendChild(below);

        var template = new DataTemplate();
        template.VisualTree = marker;
        template.Seal();
        series.MarkerTemplate = template;
    }
    //end eventHandler
}
