//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
//end imports

public class EditorChangeHighFrequencyPoints
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighFrequencyPoints(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        CategoryChartFrequency.Points = System.Convert.ToInt32(args.NewValue);
    }
    //end eventHandler
}
