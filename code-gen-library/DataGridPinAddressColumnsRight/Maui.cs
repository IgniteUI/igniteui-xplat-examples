//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPinAddressColumnsRight
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void DataGridPinAddressColumnsRight(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        grid.PinColumn(grid.ActualColumns[6], PinnedPositions.Right);
        grid.PinColumn(grid.ActualColumns[7], PinnedPositions.Right);
        grid.PinColumn(grid.ActualColumns[8], PinnedPositions.Right);
    }
    //end eventHandler
}
