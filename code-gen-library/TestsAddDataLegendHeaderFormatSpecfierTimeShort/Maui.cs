//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Charts;
//end imports

public class TestsAddDataLegendHeaderFormatSpecfierTimeShort
{

    //begin eventHandler
	//Maui: System.Action
    public  void TestsAddDataLegendHeaderFormatSpecfierTimeShort(){
        var legend = CodeGenHelper.GetDescription<XamDataLegend>("secondary");
       legend.HeaderFormatSpecifiers = new object[1] {
			new DateTimeFormatSpecifier()
			{
				Locale = "en-US",
				TimeStyle = "short"
			}
		};
    }
    //end eventHandler

}