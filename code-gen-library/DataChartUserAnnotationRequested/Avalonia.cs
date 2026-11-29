//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Inputs;
using Avalonia.Layout;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
//end imports

public class DataChartUserAnnotationRequested
{
    //begin eventHandler
    //Avalonia: Infragistics.Controls.Charts.UserAnnotationInformationRequestedEventHandler
    // The chart asks for the annotation's label, details and colours when the reader draws one from
    // the toolbar, and draws it once the dialog answers: Done finishes the annotation with what was
    // entered, and Cancel, or dismissing the dialog, abandons it.
    public async void DataChartUserAnnotationRequested(object sender, UserAnnotationInformationEventArgs args)
    {
        var chart = (XamDataChart)sender;
        var info = args.AnnotationInfo;

        var panel = new StackPanel() { Spacing = 4 };
        panel.Children.Add(new TextBlock() { Text = "Label:" });
        var labelInput = new TextBox() { Text = "Enter Label" };
        panel.Children.Add(labelInput);
        panel.Children.Add(new TextBlock() { Text = "Details:" });
        var detailsInput = new TextBox()
        {
            Text = "Enter Details",
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Height = 64
        };
        panel.Children.Add(detailsInput);
        panel.Children.Add(new TextBlock() { Text = "Badge Color:" });
        var badgeColorEditor = new XamColorEditor() { Value = new SolidColorBrush(Colors.Black) };
        panel.Children.Add(badgeColorEditor);
        panel.Children.Add(new TextBlock() { Text = "Main Color:" });
        var mainColorEditor = new XamColorEditor() { Value = new SolidColorBrush(Colors.Black) };
        panel.Children.Add(mainColorEditor);

        var dialog = new Window()
        {
            Title = "Annotation",
            Content = panel,
            SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false
        };
        var buttons = new StackPanel() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
        var done = new Button() { Content = "Done" };
        var cancel = new Button() { Content = "Cancel" };
        done.Click += (_, _) => dialog.Close(true);
        cancel.Click += (_, _) => dialog.Close(false);
        buttons.Children.Add(done);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        var owner = TopLevel.GetTopLevel(chart) as Window;
        if (owner == null) throw new System.InvalidOperationException("The annotation chart must be attached to a window.");
        var result = await dialog.ShowDialog<bool>(owner);
        if (result)
        {
            info.Label = labelInput.Text;
            info.AnnotationData = detailsInput.Text;
            info.BadgeColor = badgeColorEditor.Value;
            info.MainColor = mainColorEditor.Value;
            chart.FinishAnnotationFlow(info);
        }
        else if (info.AnnotationId != null)
        {
            chart.CancelAnnotationFlow(info.AnnotationId);
        }
    }
    //end eventHandler
}
