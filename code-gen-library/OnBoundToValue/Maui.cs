//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class OnBoundToValue
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void OnBoundToValue(object sender, DataBindingEventArgs args)
    {
        args.CellInfo.RenderValue = args.CellInfo.OriginalValue?.ToString() ?? "";
    }
    //end eventHandler
}
