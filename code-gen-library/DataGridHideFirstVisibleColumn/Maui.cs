//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridHideFirstVisibleColumn
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridHideFirstVisibleColumn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        for (var i = 0; i < grid.ActualColumns.Count; i++)
        {
            var col = grid.ActualColumns[i];
            if (!col.IsHidden)
            {
                col.IsHidden = true;
                break;
            }
        }
    }
    //end eventHandler
}
