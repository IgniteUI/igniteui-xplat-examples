//begin imports
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridColumnAnimationOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void DataGridColumnAnimationOnViewInit()
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.ColumnAddingAnimationMode = ColumnShowingAnimationMode.SlideFromLeft;
    }
    //end eventHandler
}
