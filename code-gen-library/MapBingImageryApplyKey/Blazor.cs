//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class MapBingImageryApplyKey
{
    //begin eventHandler
    public void MapBingImageryApplyKey(IgbPropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send metadata
        // requests with partial keys. Both maps show Bing imagery, so both are given the key.
        var keyEditor = CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("BingMapsKeyEditor");
        var key = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        var aerialMap = CodeGenHelper.GetDescription<IgbGeographicMap>("aboveContent");
        var roadMap = CodeGenHelper.GetDescription<IgbGeographicMap>("content");

        ((IgbBingMapsMapImagery)aerialMap.BackgroundContent).ApiKey = key;
        ((IgbBingMapsMapImagery)roadMap.BackgroundContent).ApiKey = key;
    }
    //end eventHandler
}
