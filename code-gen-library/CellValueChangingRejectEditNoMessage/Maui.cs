//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class CellValueChangingRejectEditNoMessage
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.GridCellValueChanging
    public void CellValueChangingRejectEditNoMessage(object sender, GridCellValueChangingEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.RejectEdit(args.EditID);
    }
    //end eventHandler
}
