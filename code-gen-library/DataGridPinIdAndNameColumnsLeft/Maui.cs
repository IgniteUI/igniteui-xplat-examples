//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPinIdAndNameColumnsLeft
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridPinIdAndNameColumnsLeft(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.PinColumn(grid.ActualColumns[0], PinnedPositions.Left);
        grid.PinColumn(grid.ActualColumns[1], PinnedPositions.Left);
        grid.PinColumn(grid.ActualColumns[2], PinnedPositions.Left);
    }
    //end eventHandler
}
