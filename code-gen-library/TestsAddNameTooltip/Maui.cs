//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
//end imports

public class TestsAddNameTooltip
{
    //begin eventHandler
    //Maui: System.Action
    public void TestsAddNameTooltip()
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        foreach (var series in chart.Series)
        {
            if (!series.IsLayer)
            {
                series.ChartToolTipUpdating += (sender, args) =>
                {
                    var cv = args.CurrentView;
                    if (cv == null)
                    {
                        var tv = new Label();
                        cv = tv;
                        args.CurrentView = cv;
                    }
                    var item = args.CurrentData.Item as IDictionary<string, object>;
                    if (item != null && item.ContainsKey("Name"))
                    {
                        ((Label)cv).Text = item["Name"] as string;
                    }
                };
            }
        }
    }
    //end eventHandler

}
