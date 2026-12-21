//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridPriceCellUpdating
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPriceCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = args.CellInfo.RowItem as PortfolioDataItem;
        if (item == null) return;

        var priceShiftUp = item.Change >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);
        var arrow = priceShiftUp ? "\u2191" : "\u2193";

        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label priceText;
        Microsoft.Maui.Controls.Label arrowText;
        if (panel != null)
        {
            priceText = (Microsoft.Maui.Controls.Label)panel.Children[0];
            arrowText = (Microsoft.Maui.Controls.Label)panel.Children[1];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
            priceText = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13 };
            arrowText = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, Margin = new Microsoft.Maui.Thickness(2, 0, 0, 0) };
            panel.Children.Add(priceText);
            panel.Children.Add(arrowText);
            content.Content = panel;
        }

        priceText.Text = "$" + System.Math.Round(System.Convert.ToDouble(args.CellInfo.Value), 2).ToString("F2");
        priceText.TextColor = color;
        arrowText.Text = arrow;
        arrowText.TextColor = color;
    }
    //end eventHandler
}
