//begin imports
using Infragistics.Maui.Controls.Charts;
using Microsoft.Maui.Controls;
//end imports

public class DataChartUserAnnotationTooltip
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.UserAnnotationToolTipContentUpdatingEventHandler
    // The layer hands over the tooltip's content view each time it shows an annotation: the
    // annotation's details go in a line of text, made the first time and updated after that.
    public void DataChartUserAnnotationTooltip(object sender, UserAnnotationToolTipContentUpdatingEventArgs args)
    {
        var content = args.Content;
        var tooltipText = args.AnnotationInfo.AnnotationData;
        var line = content.Content as Microsoft.Maui.Controls.Label;
        if (line == null)
        {
            line = new Microsoft.Maui.Controls.Label { TextColor = Colors.White };
            content.Content = line;
        }
        line.Text = tooltipText;
    }
    //end eventHandler
}
