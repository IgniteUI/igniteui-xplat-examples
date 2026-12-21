//begin imports
using CoreGraphics;
using UIKit;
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
    // entered, and Cancel abandons it.
    public void DataChartUserAnnotationRequested(object sender, UserAnnotationInformationEventArgs args)
    {
        var chart = (DataChartView)sender;
        var info = args.AnnotationInfo;

        var labelInput = new UITextField { Text = "Enter Label", BorderStyle = UITextBorderStyle.RoundedRect };
        var detailsInput = new UITextView { Text = "Enter Details", Font = UIFont.SystemFontOfSize(17) };
        detailsInput.Layer.BorderWidth = 1;
        detailsInput.Layer.BorderColor = UIColor.LightGray.CGColor;
        detailsInput.HeightAnchor.ConstraintEqualTo(64).Active = true;
        var badgeColorEditor = new ColorEditorView { Value = new SolidColorBrush(Colors.Black) };
        badgeColorEditor.HeightAnchor.ConstraintEqualTo(40).Active = true;
        var mainColorEditor = new ColorEditorView { Value = new SolidColorBrush(Colors.Black) };
        mainColorEditor.HeightAnchor.ConstraintEqualTo(40).Active = true;
        var done = new UIButton(UIButtonType.System);
        done.SetTitle("Done", UIControlState.Normal);
        var cancel = new UIButton(UIButtonType.System);
        cancel.SetTitle("Cancel", UIControlState.Normal);
        var buttons = new UIStackView(new UIView[] { done, cancel }) { Axis = UILayoutConstraintAxis.Horizontal, Spacing = 16 };

        var panel = new UIStackView(new UIView[]
        {
            new UILabel { Text = "Annotation", Font = UIFont.BoldSystemFontOfSize(20) },
            new UILabel { Text = "Label:" }, labelInput,
            new UILabel { Text = "Details:" }, detailsInput,
            new UILabel { Text = "Badge Color:" }, badgeColorEditor,
            new UILabel { Text = "Main Color:" }, mainColorEditor,
            buttons
        })
        {
            Axis = UILayoutConstraintAxis.Vertical,
            Spacing = 4,
            TranslatesAutoresizingMaskIntoConstraints = false
        };

        var dialog = new UIViewController();
        dialog.View.BackgroundColor = UIColor.SystemBackground;
        dialog.View.AddSubview(panel);
        var guide = dialog.View.SafeAreaLayoutGuide;
        panel.TopAnchor.ConstraintEqualTo(guide.TopAnchor, 16).Active = true;
        panel.LeadingAnchor.ConstraintEqualTo(guide.LeadingAnchor, 16).Active = true;
        panel.TrailingAnchor.ConstraintEqualTo(guide.TrailingAnchor, -16).Active = true;

        done.TouchUpInside += (s, e) => dialog.DismissViewController(true, () =>
        {
            info.Label = labelInput.Text;
            info.AnnotationData = detailsInput.Text;
            info.BadgeColor = badgeColorEditor.Value;
            info.MainColor = mainColorEditor.Value;
            chart.FinishAnnotationFlow(info);
        });
        cancel.TouchUpInside += (s, e) => dialog.DismissViewController(true, () =>
        {
            if (info.AnnotationId != null)
            {
                chart.CancelAnnotationFlow(info.AnnotationId);
            }
        });

        var presenter = chart.Window != null ? chart.Window.RootViewController : null;
        while (presenter != null && presenter.PresentedViewController != null)
        {
            presenter = presenter.PresentedViewController;
        }
        if (presenter == null)
        {
            if (info.AnnotationId != null)
            {
                chart.CancelAnnotationFlow(info.AnnotationId);
            }
            return;
        }
        // Answered only by Done or Cancel, as the other heads' dialogs are.
        dialog.ModalInPresentation = true;
        presenter.PresentViewController(dialog, true, null);
    }
    //end eventHandler
}
