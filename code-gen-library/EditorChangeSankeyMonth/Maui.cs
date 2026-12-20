//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class EditorChangeSankeyMonth
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeSankeyMonth(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var chart = CodeGenHelper.GetDescription<XamDataChart>("content");
        var month = args.NewValue.ToString();
        var series = chart.Series;
        for (var i = 0; i < series.Count; i++)
        {
            var sankey = series[i] as SankeySeries;
            if (sankey != null)
            {
                // The links carry one value column per month; reading another column animates the
                // flows to that month's values (ShouldAnimateOnDataSourceSwap + TransitionDuration).
                sankey.LinkValueMemberPath = month;
            }
        }
    }
    //end eventHandler
}
