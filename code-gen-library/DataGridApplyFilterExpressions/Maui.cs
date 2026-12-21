//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Grids;
//begin notTesting
using Infragistics.Core.Controls.DataSource;
//end notTesting
//end imports

public class DataGridApplyFilterExpressions
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void DataGridApplyFilterExpressions(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
//begin notTesting
        var factory = new FilterFactory();
        var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
        var columnEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("FilterColumnEditor");
        var modeEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("FilterModeEditor");
        var textEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("FilterTextEditor");

        var filterColumn = columnEditor.PrimitiveValue as string;
        var filterMode = modeEditor.PrimitiveValue as string;
        var filterText = (textEditor.PrimitiveValue as string) ?? "";

        grid.FilterExpressions.Clear();
        if (filterText == "")
        {
            return;
        }

        var expression = filterText.ToUpper();
        var column = factory.Property(filterColumn).ToUpper();

        FilterExpression filter;
        switch (filterMode)
        {
            case "Contains":   filter = column.Contains(expression);   break;
            case "StartsWith": filter = column.StartsWith(expression); break;
            case "EndsWith":   filter = column.EndsWith(expression);   break;
            default:           filter = column.Contains(expression);   break;
        }

        grid.FilterExpressions.Add(filter);
//end notTesting
    }
    //end eventHandler
}
