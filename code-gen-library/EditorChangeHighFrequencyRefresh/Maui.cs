//begin imports
using Infragistics.Maui.Controls.Charts;
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
//end imports

public class EditorChangeHighFrequencyRefresh
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighFrequencyRefresh(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        CategoryChartFrequency.RefreshMilliseconds = System.Convert.ToInt32(args.NewValue);
        CategoryChartFrequency.RestartTimer(CodeGenHelper.GetDescription<XamCategoryChart>("content"));
    }
    //end eventHandler
}
