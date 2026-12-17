//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class CellValueChangingRejectEdit
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.GridCellValueChanging
    public void CellValueChangingRejectEdit(object sender, GridCellValueChangingEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.SetEditError(args.EditID, "Edit canceled");
    }
    //end eventHandler
}
