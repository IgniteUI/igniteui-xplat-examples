//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAddDataLegendHeaderFormatSpecfierLongWeekday
{

    //begin eventHandler
	//Maui: System.Action
    public  void TestsAddDataLegendHeaderFormatSpecfierLongWeekday(){
		// TODO: lond weekday cannot currently be set in WPF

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