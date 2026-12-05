//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
//end imports

public class MapBingImageryApplyKey
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void MapBingImageryApplyKey(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send metadata
        // requests with partial keys. Both maps show Bing imagery, so both are given the key.
        var keyEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("BingMapsKeyEditor");
        var key = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        var aerialMap = CodeGenHelper.GetDescription<XamGeographicMap>("aboveContent");
        var roadMap = CodeGenHelper.GetDescription<XamGeographicMap>("content");

        ((BingMapsMapImagery)aerialMap.BackgroundContent).ApiKey = key;
        ((BingMapsMapImagery)roadMap.BackgroundContent).ApiKey = key;
    }
    //end eventHandler
}
