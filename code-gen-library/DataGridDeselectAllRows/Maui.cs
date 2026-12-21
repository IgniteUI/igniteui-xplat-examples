//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridDeselectAllRows
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridDeselectAllRows(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.DeselectAllRows();
    }
    //end eventHandler
}
