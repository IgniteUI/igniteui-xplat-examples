//begin imports
using Android.Graphics;
using Android.Util;
using Android.Views;
using Android.Widget;
using Infragistics.Controls.Grids;
//end imports

public class DataGridDeleteRowButtonTemplate
{
    //begin eventHandler
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Button, object> _rows =
        new System.Runtime.CompilerServices.ConditionalWeakTable<Button, object>();

    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridDeleteRowButtonTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var button = content.ChildCount > 0 ? content.GetChildAt(0) as Button : null;
        if (button == null)
        {
            button = new Button(content.Context) { Text = "Delete" };
            button.Click += (s, e) =>
            {
                var grid = CodeGenHelper.GetDescription<DataGridView>("content");
                object row;
                if (_rows.TryGetValue((Button)s, out row) && row != null)
                {
                    grid.RemoveItem(row);
                }
            };
            content.AddView(button, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, GravityFlags.Center));
        }

        button.Enabled = !args.CellInfo.IsDeleted;
        // The row the button deletes, as the XAML heads keep it in the button's Tag.
        _rows.AddOrUpdate(button, args.CellInfo.RowItem);
    }
    //end eventHandler
}
