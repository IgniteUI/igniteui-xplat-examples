//begin imports
using System;
using Infragistics.Controls.Grids;
//end imports

//begin eventHandler
/// <summary>Starts the sample's ticker once its grid is in place.</summary>
//WPF: System.Action
public void DataGridPerformanceTickerOnViewInit()
{
    var grid = CodeGenHelper.GetDescription<XamXGrid>("content");
    CodeGenHelper.GetSharedSupporting<DataGridPerformanceTicker>("DataGridPerformanceTicker").Start(grid);
}
//end eventHandler
