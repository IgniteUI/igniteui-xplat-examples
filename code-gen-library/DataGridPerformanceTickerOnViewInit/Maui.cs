//begin imports
using Infragistics.Maui.Controls.Grids;
using System;
//end imports

//begin eventHandler
/// <summary>Starts the sample's ticker once its grid is in place.</summary>
//Maui: System.Action
public void DataGridPerformanceTickerOnViewInit()
{
    CodeGenHelper.GetSharedSupporting<DataGridPerformanceTicker>("DataGridPerformanceTicker").Start(CodeGenHelper.GetDescription<XamDataGrid>("content"));
}
//end eventHandler
