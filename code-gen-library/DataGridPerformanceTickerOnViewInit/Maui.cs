//begin imports
using System;
//end imports

//begin eventHandler
/// <summary>Starts the sample's ticker once its grid is in place.</summary>
//Maui: System.Action
public void DataGridPerformanceTickerOnViewInit()
{
    CodeGenHelper.GetSharedSupporting<DataGridPerformanceTicker>("DataGridPerformanceTicker").Start();
}
//end eventHandler
