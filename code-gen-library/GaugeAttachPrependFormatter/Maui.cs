//begin imports
using Infragistics.Maui.Controls.Gauges;
//end imports

public class GaugeAttachPrependFormatter
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Gauges.FormatLinearGraphLabelHandler
    public void GaugeAttachPrependFormatter(object sender, FormatLinearGraphLabelEventArgs args)
    {
        args.Label = "$" + args.Label;
    }
    //end eventHandler
}