//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridShowLastHiddenColumn
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridShowLastHiddenColumn(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        for (var i = grid.ActualColumns.Count - 1; i >= 0; i--)
        {
            var col = grid.ActualColumns[i];
            if (col.IsHidden)
            {
                col.IsHidden = false;
                break;
            }
        }
    }
    //end eventHandler
}
