//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Maps;
using System;
//end imports

public class ShapeFileOnViewInit
{
    //begin eventHandler

    private ShapeDataSource Data;

    //Maui: System.Action
    public void ShapeFileOnViewInit()
    {
        var geoMap = CodeGenHelper.GetDescription<XamGeographicMap>("content");

        this.Data = new ShapeDataSource()
        {
            ShapefileSource = new Uri("https://static.infragistics.com/xplatform/shapes/world_countries_all.shp"),
            DatabaseSource = new Uri("https://static.infragistics.com/xplatform/shapes/world_countries_all.dbf")
        };

        var shapeSeries = (GeographicShapeSeries)geoMap.Series[0];
        shapeSeries.ShapefileDataSource = this.Data;
        geoMap.BackgroundContent = null;
    }
    //end eventHandler
}
