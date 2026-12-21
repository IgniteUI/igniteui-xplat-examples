//begin imports
using Android.App;
using Android.Widget;
using Infragistics.Controls.Charts;
using Infragistics.Controls.Inputs;
using Infragistics.Core.Graphics;
//end imports

public class DataChartUserAnnotationRequested
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Charts.UserAnnotationInformationRequestedEventHandler
    // The chart asks for the annotation's label, details and colours when the reader draws one from
    // the toolbar, and draws it once the dialog answers: Done finishes the annotation with what was
    // entered, and Cancel, or dismissing the dialog, abandons it.
    public void DataChartUserAnnotationRequested(object sender, UserAnnotationInformationEventArgs args)
    {
        var chart = (DataChartView)sender;
        var info = args.AnnotationInfo;
        var context = chart.Context;

        var panel = new LinearLayout(context) { Orientation = Orientation.Vertical };
        var padding = (int)(16 * context.Resources.DisplayMetrics.Density);
        panel.SetPadding(padding, padding, padding, 0);
        panel.AddView(new TextView(context) { Text = "Label:" });
        var labelInput = new EditText(context) { Text = "Enter Label" };
        panel.AddView(labelInput);
        panel.AddView(new TextView(context) { Text = "Details:" });
        var detailsInput = new EditText(context) { Text = "Enter Details" };
        detailsInput.SetMinLines(3);
        panel.AddView(detailsInput);
        panel.AddView(new TextView(context) { Text = "Badge Color:" });
        var badgeColorEditor = new ColorEditorView(context) { Value = new SolidColorBrush(Colors.Black) };
        panel.AddView(badgeColorEditor);
        panel.AddView(new TextView(context) { Text = "Main Color:" });
        var mainColorEditor = new ColorEditorView(context) { Value = new SolidColorBrush(Colors.Black) };
        panel.AddView(mainColorEditor);

        var finished = false;
        var dialog = new AlertDialog.Builder(context)
            .SetTitle("Annotation")
            .SetView(panel)
            .SetPositiveButton("Done", (s, e) =>
            {
                finished = true;
                info.Label = labelInput.Text;
                info.AnnotationData = detailsInput.Text;
                info.BadgeColor = badgeColorEditor.Value;
                info.MainColor = mainColorEditor.Value;
                chart.FinishAnnotationFlow(info);
            })
            .SetNegativeButton("Cancel", (s, e) => { })
            .Create();
        dialog.DismissEvent += (s, e) =>
        {
            if (!finished && info.AnnotationId != null)
            {
                chart.CancelAnnotationFlow(info.AnnotationId);
            }
        };
        dialog.Show();
    }
    //end eventHandler
}
