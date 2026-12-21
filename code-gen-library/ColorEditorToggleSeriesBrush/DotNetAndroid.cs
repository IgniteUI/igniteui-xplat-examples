//begin imports
using Infragistics.Portable.Description;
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
		var target = (DataChartView)((Toolbar)sender).Target;
		var color = e.Command.ArgumentsList[0].Value;
		if (e.Command.CommandId == "ToggleSeriesBrush" && target.Series.Count != 0)
		{
			Series series = target.Series[0];
			// The color editor's value is a color string: a known color's name ("red") or
			// "rgba(r, g, b, a)" with a 0-1 alpha.
			series.Brush = new SolidColorBrush(ParseEditorColor(color.ToString()));
		}
	}

	private static Color ParseEditorColor(string value)
	{
		var text = value.Trim();
		if (text.StartsWith("rgba(", System.StringComparison.OrdinalIgnoreCase) && text.EndsWith(")"))
		{
			// The editor writes the parts with ", " between them, and the alpha in the current culture.
			var parts = text.Substring(5, text.Length - 6).Split(new[] { ", " }, System.StringSplitOptions.None);
			return Color.FromArgb(
				(byte)System.Math.Round(double.Parse(parts[3], System.Globalization.CultureInfo.CurrentCulture) * 255.0),
				byte.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture),
				byte.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
				byte.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture));
		}
		// A known color's name is one of the Colors fields, which are named for the same colors.
		var field = typeof(Colors).GetField(text,
			System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.IgnoreCase);
		if (field == null)
		{
			throw new System.FormatException("Not a color the color editor writes: " + value);
		}
		return (Color)field.GetValue(null);
	}
	//end eventHandler
}