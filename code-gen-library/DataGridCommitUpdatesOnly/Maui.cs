//begin imports
using Infragistics.Core.Controls.DataSource;
using Infragistics.Maui.Controls.Grids;
using Infragistics.Core.Controls.DataSource.Transactions;
//end imports

public class DataGridCommitUpdatesOnly
{
    //begin eventHandler
    /// <summary>Only an update is committed; anything else the grid proposes is refused.</summary>
    //Maui: Infragistics.Maui.Controls.Grids.GridDataCommittingEventHandler
    public void DataGridCommitUpdatesOnly(object sender, GridDataCommittingEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        if (args.Changes[0].TransactionType == TransactionType.Update)
        {
            grid.AcceptCommit(args.CommitID);
        }
        else
        {
            grid.RejectCommit(args.CommitID);
        }
    }
    //end eventHandler
}
