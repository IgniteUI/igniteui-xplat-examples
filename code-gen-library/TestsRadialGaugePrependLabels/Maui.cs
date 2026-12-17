//begin imports
using Infragistics.Maui.Controls.Gauges;
using Infragistics.Portable.Description;
//end imports

public class TestsRadialGaugePrependLabels
{
    //begin eventHandler
	//Maui: Infragistics.Maui.Controls.Gauges.FormatRadialGaugeLabelHandler
    public void TestsRadialGaugePrependLabels(object sender, FormatRadialGaugeLabelEventArgs args)
    {
		object o = CodeGenHelper.FindByName<object>("LabelPrependValue");
		var parser = new JsonDictionaryParser();
		var obj = (JsonDictionaryObject)parser.Parse((string)((JsonDictionaryValue)o).Value);
		var v = (string)(obj["Text"] as JsonDictionaryValue).Value;
		args.Label = v + args.Value;
    }
    //end eventHandler
}
