//begin imports
using Infragistics.Maui.Controls;
using Infragistics.Maui.Controls.Maps;
using System;
//end imports

//begin eventHandler
/// <summary>
/// A shapefile is fetched and parsed asynchronously, so the source is given the method that turns
/// its records into data when they arrive — a method of the supporting item this one requires.
/// </summary>
//Maui: System.Action
public void MapBindingShpPointsLoad()
{
    var root = "https://static.infragistics.com/xplatform/shapes/";
    var readers = CodeGenHelper.GetSharedSupporting<MapMultipleShapesReaders>("MapMultipleShapesReaders");
    var map = CodeGenHelper.GetDescription<XamGeographicMap>("content");

    var sds = new ShapeDataSource();
    //begin testing
    var work = Infragistics.Portable.GlobalQueuedWorkState.Instance;
    const string channel = "Sample.MapBindingShpPointsLoad.Import";
    work.NotifyWorkQueued(channel);
    //end testing
    sds.ImportCompleted += (sender, args) =>
    {
        //begin testing
        try
        {
        //end testing
            if (args.Error != null) throw args.Error;
            readers.ReadPoints(sender, args, map);
        //begin testing
        }
        finally { work.NotifyWorkCompleted(channel); }
        //end testing
    };
    sds.ShapefileSource = new Uri(root + "WorldCities.shp");
    sds.DatabaseSource = new Uri(root + "WorldCities.dbf");
}
//end eventHandler
