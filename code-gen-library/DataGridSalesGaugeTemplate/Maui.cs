//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridSalesGaugeTemplate
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridSalesGaugeTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var sales = item.Sales;

        var panel = content.Content as VerticalStackLayout;
        BoxView gaugeBar;
        Microsoft.Maui.Controls.Label gaugeValue;
        if (panel != null)
        {
            var track = (Microsoft.Maui.Controls.Grid)panel.Children[0];
            gaugeBar = (BoxView)track.Children[1];
            gaugeValue = (Microsoft.Maui.Controls.Label)panel.Children[1];
        }
        else
        {
            panel = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Fill,
                Margin = new Microsoft.Maui.Thickness(16, 0, 16, 0)
            };
            // The bar is a share of the track's width: a star column of that share beside the rest.
            var track = new Microsoft.Maui.Controls.Grid { HeightRequest = 6, Margin = new Microsoft.Maui.Thickness(0, 8, 0, 0) };
            track.ColumnDefinitions.Add(new ColumnDefinition(Microsoft.Maui.GridLength.Star));
            track.ColumnDefinitions.Add(new ColumnDefinition(Microsoft.Maui.GridLength.Star));
            var gaugeTrack = new BoxView { Color = Color.FromRgba(0xDD, 0xDD, 0xDD, 0xFF), HeightRequest = 4, VerticalOptions = LayoutOptions.Center };
            Microsoft.Maui.Controls.Grid.SetColumnSpan(gaugeTrack, 2);
            gaugeBar = new BoxView { HeightRequest = 6, VerticalOptions = LayoutOptions.Center };
            track.Children.Add(gaugeTrack);
            track.Children.Add(gaugeBar);
            gaugeValue = new Microsoft.Maui.Controls.Label
            {
                FontFamily = "Verdana",
                FontSize = 13,
                HorizontalTextAlignment = Microsoft.Maui.TextAlignment.Center,
                Margin = new Microsoft.Maui.Thickness(0, 2, 0, 0)
            };
            panel.Children.Add(track);
            panel.Children.Add(gaugeValue);
            content.Content = panel;
        }

        Color active;
        if (sales < 400000) active = Color.FromRgba(211, 17, 3, 255);
        else if (sales < 650000) active = Colors.Orange;
        else active = Color.FromRgba(21, 190, 6, 255);

        gaugeValue.TextColor = active;
        gaugeBar.Color = active;

        var gaugeFraction = System.Math.Min(1.0, sales / 990000.0);
        var trackGrid = (Microsoft.Maui.Controls.Grid)gaugeBar.Parent;
        trackGrid.ColumnDefinitions[0].Width = new Microsoft.Maui.GridLength(gaugeFraction, Microsoft.Maui.GridUnitType.Star);
        trackGrid.ColumnDefinitions[1].Width = new Microsoft.Maui.GridLength(1.0 - gaugeFraction, Microsoft.Maui.GridUnitType.Star);

        gaugeValue.Text = "$" + (sales / 1000) + ",000";
    }
    //end eventHandler
}
