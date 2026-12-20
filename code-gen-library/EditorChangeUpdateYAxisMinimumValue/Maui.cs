//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
using System;
//end imports

public class EditorChangeUpdateYAxisMinimumValue
{

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeUpdateYAxisMinimumValue(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {        
        var yAxisMinimumVal = args.NewValue;
        var chart = CodeGenHelper.GetDescription<XamCategoryChart>("content");
        chart.YAxisMinimumValue = Convert.ToDouble(yAxisMinimumVal);
    }
    //end eventHandler
}
