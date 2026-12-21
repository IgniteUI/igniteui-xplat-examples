//begin imports
using Infragistics.Maui.Controls.Charts;
using Infragistics.Maui.Controls.Inputs;
using Microsoft.Maui.Controls;
//end imports

public class DataChartUserAnnotationRequested
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Charts.UserAnnotationInformationRequestedEventHandler
    // The chart asks for the annotation's label, details and colours when the reader draws one from
    // the toolbar, and draws it once the dialog answers: Done finishes the annotation with what was
    // entered, and Cancel abandons it.
    public async void DataChartUserAnnotationRequested(object sender, UserAnnotationInformationEventArgs args)
    {
        var chart = (XamDataChart)sender;
        var info = args.AnnotationInfo;

        var labelInput = new Entry { Text = "Enter Label" };
        var detailsInput = new Editor { Text = "Enter Details", HeightRequest = 64, AutoSize = EditorAutoSizeOption.Disabled };
        var badgeColorEditor = new XamColorEditor { Value = new Infragistics.Maui.SolidColorBrush(Colors.Black) };
        var mainColorEditor = new XamColorEditor { Value = new Infragistics.Maui.SolidColorBrush(Colors.Black) };
        var done = new Microsoft.Maui.Controls.Button { Text = "Done" };
        var cancel = new Microsoft.Maui.Controls.Button { Text = "Cancel" };

        var panel = new VerticalStackLayout { Spacing = 4, Padding = new Microsoft.Maui.Thickness(16) };
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Annotation", FontSize = 20 });
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Label:" });
        panel.Children.Add(labelInput);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Details:" });
        panel.Children.Add(detailsInput);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Badge Color:" });
        panel.Children.Add(badgeColorEditor);
        panel.Children.Add(new Microsoft.Maui.Controls.Label { Text = "Main Color:" });
        panel.Children.Add(mainColorEditor);
        var buttons = new HorizontalStackLayout { Spacing = 8 };
        buttons.Children.Add(done);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);

        // A modal page answers as a dialog does: the task completes with the button pressed.
        var answer = new System.Threading.Tasks.TaskCompletionSource<bool>();
        var dialog = new ContentPage { Title = "Annotation", Content = panel };
        done.Clicked += (s, e) => answer.TrySetResult(true);
        cancel.Clicked += (s, e) => answer.TrySetResult(false);

        var navigation = chart.Window != null && chart.Window.Page != null ? chart.Window.Page.Navigation : null;
        if (navigation == null)
        {
            if (info.AnnotationId != null)
            {
                chart.CancelAnnotationFlow(info.AnnotationId);
            }
            return;
        }
        await navigation.PushModalAsync(dialog);
        var accepted = await answer.Task;
        await navigation.PopModalAsync();

        if (accepted)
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
