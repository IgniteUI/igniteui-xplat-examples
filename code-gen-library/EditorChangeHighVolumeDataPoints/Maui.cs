//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
//end imports

public class EditorChangeHighVolumeDataPoints
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Layouts.PropertyEditorPropertyDescriptionChangedEventHandler
    public void EditorChangeHighVolumeDataPoints(object sender, PropertyEditorPropertyDescriptionChangedEventArgs args)
    {
        CategoryChartVolumeData.Count = System.Convert.ToInt32(args.NewValue);
    }
    //end eventHandler
}
