//begin imports
using CoreGraphics;
using UIKit;
using Infragistics.Controls.Charts;
//end imports

public class DataChartUserAnnotationTooltip
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.UserAnnotationToolTipContentUpdatingEventHandler
    // The layer hands over the tooltip's content view each time it shows an annotation: the
    // annotation's details go in a line of text, made the first time and updated after that.
    public void DataChartUserAnnotationTooltip(object sender, UserAnnotationToolTipContentUpdatingEventArgs args)
    {
        var container = (UIView)args.Content;
        var tooltipText = args.AnnotationInfo.AnnotationData;
        var line = container.Subviews.Length > 0 ? container.Subviews[0] as UILabel : null;
        if (line == null)
        {
            line = new UILabel { TextColor = UIColor.White };
            container.AddSubview(line);
        }
        line.Text = tooltipText;
        line.SizeToFit();
    }
    //end eventHandler
}
