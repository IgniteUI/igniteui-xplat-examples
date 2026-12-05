//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
//end imports

public class EditorChangeHighFrequencyRefresh
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighFrequencyRefresh(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.RefreshMilliseconds = System.Convert.ToInt32(args.NewValue);
        CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("RefreshInfo").PrimitiveValue = frequency.RefreshText();
        frequency.RestartTimer(CodeGenHelper.GetDescription<XamCategoryChart>("content"));
    }
    //end eventHandler
}
