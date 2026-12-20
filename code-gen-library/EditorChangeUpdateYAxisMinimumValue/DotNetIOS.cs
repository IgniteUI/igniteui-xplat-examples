//begin imports
using Infragistics.Controls;
using Infragistics.Portable.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using System;
//end imports

public class EditorChangeUpdateYAxisMinimumValue
{

    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateYAxisMinimumValue(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {        
        var yAxisMinimumVal = args.NewValue;
        var chart = CodeGenHelper.GetDescription<CategoryChartView>("content");
        chart.YAxisMinimumValue = Convert.ToDouble(yAxisMinimumVal);
    }
    //end eventHandler
}
