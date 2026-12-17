//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class OnBoundToRowIndex
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void OnBoundToRowIndex(object sender, DataBindingEventArgs args)
    {
        args.CellInfo.RenderValue = args.CellInfo.DataRow.ToString();
    }
    //end eventHandler
}
