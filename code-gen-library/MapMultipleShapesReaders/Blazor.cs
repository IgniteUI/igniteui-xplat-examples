//begin imports
using IgniteUI.Blazor.Controls;
//end imports

//begin supportingTypes
/// <summary>
/// What each of the three shapefiles becomes once it has loaded: records turned into data, bound to
/// the series that draws them.
///
/// These are handlers for a shape data source's ImportCompleted, and the source is created in code by
/// the item that requires this one — so there is nothing in a description to bind them to, and they
/// are not initializers either. A supporting item is what they are: a type asked for by name, whose
/// methods the loader wires up.
/// </summary>
public class MapMultipleShapesReaders
{
    //begin readPolygons
    /// <summary>Country shapes, with the fields the tooltip shows taken from the .DBF file.</summary>
    // The map is handed in by the item that loads the shapefile: a supporting type has no component of
    // its own to look one up in.
    public void ReadPolygons(object sender, EventArgs e, IgbGeographicMap map)
    {
        var sds = sender as IgbShapeDataSource;
        var geoPolygons = new List<object>();
        // parsing shapefile data and creating geo-polygons
        foreach (var record in sds.GetPointData())
        {
            // using field/column names from .DBF file
            geoPolygons.Add(new
            {
                points = record.Points,
                name = record.FieldValues["NAME"],
                gdp = record.FieldValues["GDP"],
                population = record.FieldValues["POPULATION"]
            });
        }
        var polygonSeries = map.Series[0] as IgbGeographicShapeSeries;
        polygonSeries.DataSource = geoPolygons;
    }
    //end readPolygons

    //begin readPolylines
    /// <summary>Connections between places, each record one path.</summary>
    public void ReadPolylines(object sender, EventArgs e, IgbGeographicMap map)
    {
        var sds = sender as IgbShapeDataSource;
        var geoPolylines = new List<object>();
        // parsing shapefile data and creating geo-polylines
        foreach (var record in sds.GetPointData())
        {
            // using field/column names from .DBF file
            geoPolylines.Add(new
            {
                points = record.Points,
                name = record.FieldValues["Name"],
                capacity = record.FieldValues["CapacityG"],
                distance = record.FieldValues["DistanceKM"],
                service = record.FieldValues["InService"]
            });
        }
        var lineSeries = map.Series[1] as IgbGeographicPolylineSeries;
        lineSeries.DataSource = geoPolylines;
    }
    //end readPolylines

    //begin readPoints
    /// <summary>Cities with a known population, one point per record.</summary>
    public void ReadPoints(object sender, EventArgs e, IgbGeographicMap map)
    {
        var sds = sender as IgbShapeDataSource;
        var geoLocations = new List<object>();
        // parsing shapefile data and creating geo-locations
        foreach (var record in sds.GetPointData())
        {
            var pop = (double)record.FieldValues["POPULATION"];
            if (pop > 0)
            {
                // each of these records holds a single point
                // using field/column names from .DBF file
                geoLocations.Add(new
                {
                    latitude = record.Points[0][0].Y,
                    longitude = record.Points[0][0].X,
                    city = record.FieldValues["NAME"],
                    population = pop
                });
            }
        }
        for (var i = 0; i < map.Series.Count; i++)
        {
            var symbolSeries = map.Series[i] as IgbGeographicSymbolSeries;
            if (symbolSeries != null && symbolSeries.Name == "symbolSeries")
            {
                symbolSeries.DataSource = geoLocations;
                return;
            }
        }
        throw new InvalidOperationException("No geographic symbol series named symbolSeries.");
    }
    //end readPoints
}
//end supportingTypes
