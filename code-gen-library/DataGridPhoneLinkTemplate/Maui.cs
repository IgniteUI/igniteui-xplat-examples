//begin imports
using Infragistics.Maui.Controls.Grids;
using Microsoft.Maui.Controls;
//end imports

public class DataGridPhoneLinkTemplate
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridPhoneLinkTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var item = (EmployeesSalesDataItem)args.CellInfo.RowItem;
        var phone = item.Phone;

        // A link-styled label that dials the number when tapped, as the XAML heads' hyperlink does.
        var label = content.Content as Microsoft.Maui.Controls.Label;
        if (label == null)
        {
            label = new Microsoft.Maui.Controls.Label
            {
                FontFamily = "Verdana",
                FontSize = 13,
                TextColor = Color.FromRgba(0x42, 0x86, 0xF4, 0xFF),
                TextDecorations = Microsoft.Maui.TextDecorations.Underline,
                VerticalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = Microsoft.Maui.TextAlignment.Center
            };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (s, e) =>
            {
                var number = ((Microsoft.Maui.Controls.Label)s).Text;
                Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new System.Uri("tel:" + number));
            };
            label.GestureRecognizers.Add(tap);
            content.Content = label;
        }

        label.Text = phone;
    }
    //end eventHandler
}
