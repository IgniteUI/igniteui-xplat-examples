//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Navigation;
using System;
//end imports

public class ZoomSliderOverviewResolvingAxisValue
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Navigation.ZoomSliderResolvingAxisValueEventHandler
    // The zoom slider's thumb callouts show the population at the thumb, abbreviated (e.g. 25.3M), read
    // off the main chart's logarithmic population axis.
    public void ZoomSliderOverviewResolvingAxisValue(object sender, ZoomSliderResolvingAxisValueEventArgs args)
    {
        var xAxis = CodeGenHelper.FindByName<NumericXAxis>("mainXAxis");
        var min = xAxis.ActualMinimumValue;
        var max = xAxis.ActualMaximumValue;
        if (!(min > 0 && max > min))
        {
            return;
        }
        var logMin = Math.Log(min);
        var value = Math.Exp(logMin + args.Position * (Math.Log(max) - logMin));

        var suffixes = new string[] { "", "K", "M", "B", "T" };
        var suffix = 0;
        while (value >= 1000 && suffix < suffixes.Length - 1)
        {
            value = value / 1000;
            suffix++;
        }
        args.Value = Math.Round(value, 1).ToString(System.Globalization.CultureInfo.InvariantCulture) + suffixes[suffix];
    }
    //end eventHandler
}
