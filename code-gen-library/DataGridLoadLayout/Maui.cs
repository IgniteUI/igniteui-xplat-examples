//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridLoadLayout
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridLoadLayout(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var state = CodeGenHelper.GetSharedSupporting<DataGridLayoutState>("DataGridLayoutState");
        if (string.IsNullOrEmpty(state.SavedLayout)) return;
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        if (grid == null) return;
        grid.LoadLayout(state.SavedLayout);
    }
    //end eventHandler
}
