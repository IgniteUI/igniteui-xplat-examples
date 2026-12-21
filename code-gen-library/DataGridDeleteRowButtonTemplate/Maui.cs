//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridDeleteRowButtonTemplate
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridDeleteRowButtonTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var button = content.Content as Microsoft.Maui.Controls.Button;
        if (button == null)
        {
            button = new Microsoft.Maui.Controls.Button { Text = "Delete" };
            button.Clicked += (s, e) =>
            {
                var grid = CodeGenHelper.GetDescription<XamDataGrid>("content");
                var row = ((Microsoft.Maui.Controls.Button)s).CommandParameter;
                if (row != null)
                {
                    grid.RemoveItem(row);
                }
            };
            content.Content = button;
        }

        button.IsEnabled = !args.CellInfo.IsDeleted;
        // The row the button deletes, as the XAML heads keep it in the button's Tag.
        button.CommandParameter = args.CellInfo.RowItem;
    }
    //end eventHandler
}
