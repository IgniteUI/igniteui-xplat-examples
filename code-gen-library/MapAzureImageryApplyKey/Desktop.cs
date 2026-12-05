//begin imports
using Infragistics.Controls.Description;
using Infragistics.Controls.Layouts;
using Infragistics.Controls.Maps;
//end imports

public class MapAzureImageryApplyKey
{
    //begin eventHandler
    //WPF: Infragistics.Controls.Layouts.PropertyEditorPropertyDescriptionButtonClickEventHandler
    public void MapAzureImageryApplyKey(object sender, PropertyEditorPropertyDescriptionButtonClickEventArgs args)
    {
        // The key row only holds what is typed: applying it on every keystroke would send tile requests
        // with partial keys. Azure asks both the base map and the overlay drawn over it for the key.
        var keyEditor = CodeGenHelper.FindByName<PropertyEditorPropertyDescription>("AzureMapsKeyEditor");
        var key = ((keyEditor.PrimitiveValue as string) ?? "").Trim();
        var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");
        var series = CodeGenHelper.FindByName<GeographicTileSeries>("imagerySeries");

        ((AzureMapsImagery)map.BackgroundContent).ApiKey = key;
        ((AzureMapsImagery)series.TileImagery).ApiKey = key;
    }
    //end eventHandler
}
