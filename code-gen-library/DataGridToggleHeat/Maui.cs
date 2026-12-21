//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridToggleHeat
{
    //begin emitterOnly
    // UseHeatBackground is owned by DataGridLiveDataTickerOnViewInit. The handlers
    // merge into one sample class at sample-emission time; this stub keeps the
    // per-handler library Holder compilable in isolation.
    public bool UseHeatBackground = true;
    //end emitterOnly

    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void DataGridToggleHeat(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        this.UseHeatBackground = args.NewValue is bool b && b;
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        if (grid != null) grid.InvalidateVisibleRows();
    }
    //end eventHandler
}
