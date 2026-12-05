//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorChangeHighFrequencyRefresh
{
    //begin eventHandler
    public void EditorChangeHighFrequencyRefresh(IgbPropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        var frequency = CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency");
        frequency.RefreshMilliseconds = System.Convert.ToInt32(args.NewValue);
        CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("refreshInfo").PrimitiveValue = frequency.RefreshText();
        frequency.RestartTimer(CodeGenHelper.GetDescription<IgbCategoryChart>("content"));
    }
    //end eventHandler
}
