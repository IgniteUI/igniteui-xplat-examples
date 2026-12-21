//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridPerformancePercentCellUpdating
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPerformancePercentCellUpdating(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var value = System.Convert.ToDouble(args.CellInfo.Value);
        var priceShiftUp = value >= 0;
        var color = priceShiftUp ? Color.FromRgba(0x4E, 0xB8, 0x62, 0xFF) : Color.FromRgba(0xFF, 0x13, 0x4A, 0xFF);

        // The value with a coloured bar on its right edge, as the XAML heads' right-border Border draws it.
        var panel = content.Content as HorizontalStackLayout;
        Microsoft.Maui.Controls.Label text;
        BoxView edge;
        if (panel != null)
        {
            text = (Microsoft.Maui.Controls.Label)panel.Children[0];
            edge = (BoxView)panel.Children[1];
        }
        else
        {
            panel = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, Spacing = 5 };
            text = new Microsoft.Maui.Controls.Label { FontFamily = "Verdana", FontSize = 13, VerticalOptions = LayoutOptions.Center };
            edge = new BoxView { WidthRequest = 4, VerticalOptions = LayoutOptions.Fill };
            panel.Children.Add(text);
            panel.Children.Add(edge);
            content.Content = panel;
        }

        text.Text = value.ToString("F2") + "%";
        edge.Color = color;
    }
    //end eventHandler
}
