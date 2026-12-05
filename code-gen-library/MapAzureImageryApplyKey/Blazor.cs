//begin imports
using IgniteUI.Blazor.Controls;
//end imports

public class MapAzureImageryApplyKey
{
    //begin eventHandler
    public void MapAzureImageryApplyKey(IgbPropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. Azure asks both the base map and the overlay drawn over it for the key.
        var keyEditor = CodeGenHelper.FindByName<IgbPropertyEditorPropertyDescription>("AzureMapsKeyEditor");
        var key = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");
        var series = CodeGenHelper.FindByName<IgbGeographicTileSeries>("imagerySeries");

        ((IgbAzureMapsImagery)map.BackgroundContent).ApiKey = key;
        ((IgbAzureMapsImagery)series.TileImagery).ApiKey = key;
    }
    //end eventHandler
}
