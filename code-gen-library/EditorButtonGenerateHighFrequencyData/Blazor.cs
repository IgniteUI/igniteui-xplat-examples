//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class EditorButtonGenerateHighFrequencyData
{
    //begin eventHandler
    public void EditorButtonGenerateHighFrequencyData(IgbPropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        CodeGenHelper.GetSharedSupporting<CategoryChartFrequency>("CategoryChartFrequency").Generate(CodeGenHelper.GetDescription<IgbCategoryChart>("content"));
    }
    //end eventHandler
}
