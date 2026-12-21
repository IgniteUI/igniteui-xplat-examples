//begin imports
using CoreGraphics;
using Foundation;
using UIKit;
using Infragistics.Controls.Grids;
//end imports

public class DataGridDeleteRowButtonTemplate
{
    //begin eventHandler
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<UIButton, object> _rows =
        new System.Runtime.CompilerServices.ConditionalWeakTable<UIButton, object>();

    //WPF: Infragistics.Controls.Grids.TemplateCellUpdatingEventHandler
    public void DataGridDeleteRowButtonTemplate(object sender, TemplateCellUpdatingEventArgs args)
    {
        var content = args.Content;
        var button = content.Subviews.Length > 0 ? content.Subviews[0] as UIButton : null;
        if (button == null)
        {
            button = new UIButton(UIButtonType.System);
            button.SetTitle("Delete", UIControlState.Normal);
            button.TouchUpInside += (s, e) =>
            {
                var grid = CodeGenHelper.GetDescription<DataGridView>("content");
                object row;
                if (_rows.TryGetValue((UIButton)s, out row) && row != null)
                {
                    grid.RemoveItem(row);
                }
            };
            button.Frame = content.Bounds;
            button.AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight;
            content.AddSubview(button);
        }

        button.Enabled = !args.CellInfo.IsDeleted;
        // The row the button deletes, as the XAML heads keep it in the button's Tag.
        _rows.AddOrUpdate(button, args.CellInfo.RowItem);
    }
    //end eventHandler
}
