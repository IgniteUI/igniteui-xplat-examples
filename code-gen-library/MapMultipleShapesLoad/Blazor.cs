//begin imports
using IgniteUI.Blazor.Controls;
//end imports

//begin eventHandler
/// <summary>
/// Three shapefiles, each read into the series that draws it. A shapefile is fetched and parsed
/// asynchronously, so each source is given the method that turns its records into data when it
/// arrives — those methods belong to the supporting item this one requires.
/// </summary>
public void MapMultipleShapesLoad()
{
    var root = "https://static.infragistics.com/xplatform/shapes/";
    var readers = CodeGenHelper.GetSharedSupporting<MapMultipleShapesReaders>("MapMultipleShapesReaders");
    var map = CodeGenHelper.GetDescription<IgbGeographicMap>("content");

    var sdsPolygons = new IgbShapeDataSource()
    {
        ShapefileSource = root + "WorldCountries.shp",
        DatabaseSource = root + "WorldCountries.dbf"
    };
    sdsPolygons.ImportCompleted += (sender, args) => readers.ReadPolygons(sender, args, map);
    sdsPolygons.DataBind();

    var sdsPolylines = new IgbShapeDataSource()
    {
        ShapefileSource = root + "WorldCableRoutes.shp",
        DatabaseSource = root + "WorldCableRoutes.dbf"
    };
    sdsPolylines.ImportCompleted += (sender, args) => readers.ReadPolylines(sender, args, map);
    sdsPolylines.DataBind();

    var sdsLocations = new IgbShapeDataSource()
    {
        ShapefileSource = root + "WorldCities.shp",
        DatabaseSource = root + "WorldCities.dbf"
    };
    sdsLocations.ImportCompleted += (sender, args) => readers.ReadPoints(sender, args, map);
    sdsLocations.DataBind();
}
//end eventHandler
