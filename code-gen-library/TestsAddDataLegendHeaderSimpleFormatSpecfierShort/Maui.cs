//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAddDataLegendHeaderSimpleFormatSpecfierShort
{

    //begin eventHandler
	//Maui: System.Action
    public  void TestsAddDataLegendHeaderSimpleFormatSpecfierShort(){
        var legend = CodeGenHelper.GetDescription<XamDataLegend>("secondary");
       legend.HeaderFormatSpecifiers = new object[1] {
			new DateTimeFormatSpecifier()
			{
				Locale = "en-US",
				DateStyle = "short"
			}
		};
    }
    //end eventHandler

}