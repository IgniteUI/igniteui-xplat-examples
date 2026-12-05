//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
//end imports

public class MapAllImageryApplyAzureKey
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void MapAllImageryApplyAzureKey(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. An Azure style chosen before the key was entered gets it now; the other
        // sources need no key, and an Azure style chosen later reads the key row itself.
        var keyEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("AzureMapsKeyEditor");
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var azure = map.BackgroundContent as AzureMapsImagery;
        if (azure != null)
        {
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        }
    }
    //end eventHandler
}
