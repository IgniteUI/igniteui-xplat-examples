//begin imports
using IgniteUI.Blazor.Controls;
using System;
//end imports

//begin eventHandler
/// <summary>
/// A shapefile is fetched and parsed asynchronously, so the source is given the method that turns
/// its records into data when they arrive — a method of the supporting item this one requires.
/// </summary>
public void MapBindingShpPointsLoad()
{
    var root = "https://static.infragistics.com/xplatform/shapes/";
    var readers = CodeGenHelper.GetSharedSupporting<MapMultipleShapesReaders>("MapMultipleShapesReaders");
    var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");

    var sds = new IgbShapeDataSource()
    {
        ShapefileSource = root + "WorldCities.shp",
        DatabaseSource = root + "WorldCities.dbf"
    };
    //begin testing
    var work = GlobalQueuedWorkState.Instance;
    const string channel = "Sample.MapBindingShpPointsLoad.Import";
    work.NotifyWorkQueued(channel);
    //end testing
    sds.ImportCompleted += (sender, args) =>
    {
        //begin testing
        try { readers.ReadPoints(sender, args, map); }
        //end testing
        //begin notTesting
        readers.ReadPoints(sender, args, map);
        //end notTesting
        //begin testing
        finally { work.NotifyWorkCompleted(channel); }
        //end testing
    };
    sds.DataBind();
}
//end eventHandler
