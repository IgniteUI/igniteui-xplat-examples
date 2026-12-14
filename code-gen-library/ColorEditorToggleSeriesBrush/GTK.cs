//begin imports
using Infragistics.Controls;
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Charts;
using Infragistics.Core.Graphics;
//end imports

public class ColorEditorToggleSeriesBrush
{
	//begin eventHandler
	//WPF: Infragistics.Controls.Layouts.ToolCommandEventHandler
	public void ColorEditorToggleSeriesBrush(object sender, ToolCommandEventArgs e)
	{
		var target = (XamDataChart)((XamToolbar)sender).Target;
		if (e.Command.CommandId == "ToggleSeriesBrush" && target.Series.Count != 0)
		{
			// The color editor's value is the brush that was picked.
			var brush = (Brush)e.Command.ArgumentsList[0].Value;
			Series series = target.Series[0];
			series.Brush = brush;
		}
	}
	//end eventHandler
}
