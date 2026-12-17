//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class GroupG1GreaterThan
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.GridCustomFilterRequestedEventHandler
    public void GroupG1GreaterThan(object sender, GridCustomFilterRequestedEventArgs args)
    {
        args.Expression = args.FilterFactory.Property("Group").IsEqualTo("G1")
            .And(args.FilterFactory.Property(args.Column.Field).IsGreaterThan(args.Value));
    }
    //end eventHandler
}
