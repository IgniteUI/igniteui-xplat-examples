//begin imports
using Android.Graphics;
using Android.Views;
using Android.Widget;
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
        var container = (ViewGroup)args.Content;
        var tooltipText = args.AnnotationInfo.AnnotationData;
        var line = container.ChildCount > 0 ? container.GetChildAt(0) as TextView : null;
        if (line == null)
        {
            line = new TextView(container.Context);
            line.SetTextColor(Android.Graphics.Color.White);
            container.AddView(line, new ViewGroup.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));
        }
        line.Text = tooltipText;
    }
    //end eventHandler
}
