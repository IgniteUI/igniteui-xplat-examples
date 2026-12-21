//begin imports
using System;
using System.Collections;
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridPinSampleEmployeesOnViewInit
{
    //begin eventHandler
    //Maui: System.Action
    public void DataGridPinSampleEmployeesOnViewInit()
    {
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        var data = CodeGenHelper.FindByName<IList>("EmployeesSalesData");
        grid.PinnedItems.Add(data[2]);
        grid.PinnedItems.Add(data[4]);
    }
    //end eventHandler
}
