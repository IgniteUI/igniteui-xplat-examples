//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Grids;
//end imports

public class DataGridTemplateGridLayout
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridTemplateGridLayout(object sender, TemplateCellUpdatingEventArgs args)
    {
        // Each template cell shows a grid layout, the app's own content.
        var content = args.Content;
        if (!(content.Child is IggGridLayout))
        {
            if (content.Child != null)
            {
                content.Remove(content.Child);
            }
            var layout = new IggGridLayout();
            content.Add(layout);
            layout.ShowAll();
        }
    }
    //end eventHandler
}
