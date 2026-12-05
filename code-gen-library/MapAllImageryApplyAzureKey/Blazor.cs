//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class MapAllImageryApplyAzureKey
{
    //begin eventHandler
    public void MapAllImageryApplyAzureKey(IgbPropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. An Azure style chosen before the key was entered gets it now; the other
        // sources need no key, and an Azure style chosen later reads the key row itself.
        var keyEditor = CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("AzureMapsKeyEditor");
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var azure = map.BackgroundContent as IgbAzureMapsImagery;
        if (azure != null)
        {
            azure.ApiKey = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        }
    }
    //end eventHandler
}
