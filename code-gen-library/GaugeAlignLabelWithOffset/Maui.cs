//begin imports
using Infragistics.Maui.Controls.Gauges;
//end imports

public class GaugeAlignLabelWithOffset
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Gauges.AlignLinearGraphLabelHandler
    public void GaugeAlignLabelWithOffset(object sender, AlignLinearGraphLabelEventArgs args)
    {
        args.OffsetX += 15;
        args.OffsetY += 12;
    }
    //end eventHandler
}