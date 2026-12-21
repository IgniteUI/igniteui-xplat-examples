//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridAddressLinesTemplate
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridAddressLinesTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;

        var panel = content.Content as VerticalStackLayout;
        Microsoft.Maui.Controls.Label line1;
        Microsoft.Maui.Controls.Label line2;
        if (panel != null)
        {
            line1 = (Microsoft.Maui.Controls.Label)panel.Children[0];
            line2 = (Microsoft.Maui.Controls.Label)panel.Children[1];
        }
        else
        {
            panel = new VerticalStackLayout { VerticalOptions = LayoutOptions.Center };
            line1 = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, TextColor = Color.FromRgba(24, 29, 31, 255) };
            line2 = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, TextColor = Color.FromRgba(24, 29, 31, 255) };
            panel.Children.Add(line1);
            panel.Children.Add(line2);
            content.Content = panel;
        }

        line1.Text = item.Street;
        line2.Text = item.City + ", " + item.Country;
    }
    //end eventHandler
}
