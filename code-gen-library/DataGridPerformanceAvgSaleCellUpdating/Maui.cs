//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridPerformanceAvgSaleCellUpdating
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformanceAvgSaleCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = args.CellInfo.RowItem as SalesPerson;
        if (item == null) return;

        var priceShiftUp = item.Change >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);

        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label priceText;
        if (panel != null)
        {
            priceText = (Microsoft.Maui.Controls.Label)panel.Children[0];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
            priceText = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13 };
            panel.Children.Add(priceText);
            content.Content = panel;
        }

        priceText.Text = "$" + System.Math.Round(System.Convert.ToDouble(args.CellInfo.Value), 2).ToString("F2");
        priceText.TextColor = color;
    }
    //end eventHandler
}
