//begin imports
using Infragistics.Portable.Description;
using Infragistics.Maui.Controls.Layouts;
using Infragistics.Maui.Controls.Charts;
//end imports

public class ColorEditorToggleSeriesBrush
{
	//begin eventHandler
	//Maui: Infragistics.Maui.Controls.Layouts.ToolCommandEventHandler
	public void ColorEditorToggleSeriesBrush(object sender, ToolCommandEventArgs e)
	{
		var target = (XamDataChart)((Toolbar)sender).Target;
		var color = e.Command.ArgumentsList[0].Value;
		if (e.Command.CommandId == "ToggleSeriesBrush" && target.Series.Count != 0)
		{
			Series series = target.Series[0];
			// The color editor's value is a MAUI Color, or a color string MAUI can parse.
			series.Brush = new SolidColorBrush(color is Color c ? c : Color.Parse(color.ToString()));
		}
	}
	//end eventHandler
}