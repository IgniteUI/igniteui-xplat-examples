//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAddDataLegendHeaderSimpleFormatSpecfier
{

    //begin eventHandler
	//Maui: System.Action
    public  void TestsAddDataLegendHeaderSimpleFormatSpecfier(){
        var legend = CodeGenHelper.GetDescription<XamDataLegend>("secondary");
       legend.HeaderFormatSpecifiers = new object[1] {
			new DateTimeFormatSpecifier()
			{
				Locale = "en-US",
				DateStyle = "long"
			}
		};
    }
    //end eventHandler

}