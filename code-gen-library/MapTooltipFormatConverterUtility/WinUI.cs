//begin imports
using System;
using System.Globalization;
using Microsoft.UI.Xaml.Data;
//end imports

//begin supportingTypes
// Writes a map tooltip's numbers the way the web samples write them: a temperature in degrees
// Celsius, a population in millions, and a coordinate as a map reader names it, with a hemisphere
// letter rather than a sign and a three-figure longitude without its decimal.
//
// Which of these a value is travels as the ConverterParameter. WinUI's Binding has no StringFormat,
// so the writing has to happen in a converter; the WPF Xaml.xaml uses the same one, so the two
// spellings of the tooltip say the same thing.
public class MapTooltipFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value == null)
        {
            return null;
        }
        var culture = CultureInfo.CurrentCulture;
        var number = System.Convert.ToDouble(value, culture);
        switch (parameter as string)
        {
            case "Temperature":
                return number.ToString("0.0", culture) + "°C";
            case "Population":
                return number.ToString("0.0", culture) + " M";
            case "Latitude":
                return Math.Abs(number).ToString("0.0", culture) + "°" + (number > 0 ? "N" : "S");
            case "Longitude":
                var magnitude = Math.Abs(number);
                return magnitude.ToString(magnitude < 100 ? "0.0" : "0", culture) + (number > 0 ? "°E" : "°W");
        }
        throw new ArgumentException("MapTooltipFormatConverter does not know how to write a value as \"" + parameter + "\".", "parameter");
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotSupportedException();
    }
}
//end supportingTypes
