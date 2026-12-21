//begin imports
using Infragistics.Controls.Maps;
using Infragistics.Controls.Charts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using Infragistics.Core.Graphics;
//end imports

public class MapTypeScatterDensitySeriesOnViewInit
{
    //begin eventHandler
    public class AusPlace
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    //WPF: System.Action
    public async void MapTypeScatterDensitySeriesOnViewInit()
    {
        var map = CodeGenHelper.GetDescription<GeographicMapView>("content");
        var url = "https://static.infragistics.com/xplatform/data/AusPlaces.csv";
        //begin testing
        var work = Infragistics.Portable.GlobalQueuedWorkState.Instance;
        const string workChannel = "Sample.MapTypeScatterDensitySeriesOnViewInit.Load";
        work.NotifyWorkQueued(workChannel);
        try
        {
        //end testing
            using (var client = new HttpClient())
            {
                var csv = await client.GetStringAsync(url);
                var csvLines = csv.Split('\n');
                var geoLocations = new List<AusPlace>();
                // parsing CSV data and creating geographic locations
                for (int i = 1; i < csvLines.Length; i++)
                {
                    var columns = csvLines[i].Split(',');
                    if (columns.Length < 3) continue;
                    geoLocations.Add(new AusPlace
                    {
                        Name = columns[0],
                        Longitude = double.Parse(columns[1], CultureInfo.InvariantCulture),
                        Latitude = double.Parse(columns[2], CultureInfo.InvariantCulture)
                    });
                }
                // creating the high density series with the loaded data
                var series = new GeographicHighDensityScatterSeries
                {
                    Name = "hdSeries",
                    DataSource = geoLocations,
                    LongitudeMemberPath = "Longitude",
                    LatitudeMemberPath = "Latitude",
                    HeatMaximumColor = Colors.Red,
                    HeatMinimumColor = Colors.Black,
                    HeatMinimum = 0,
                    HeatMaximum = 5,
                    PointExtent = 1,
                    MouseOverEnabled = true
                };
                if (geoLocations.Count == 0) throw new InvalidOperationException("The CSV contained no geographic locations.");
                var rendered = new TaskCompletionSource<bool>();
                // MAUI raises the series' PropertyChanged for its read-only ProgressiveStatus as the native series reports it.
                System.ComponentModel.PropertyChangedEventHandler progressChanged = (sender, e) =>
                {
                    if (e.PropertyName == "ProgressiveStatus" && series.ProgressiveStatus == 100) rendered.TrySetResult(true);
                };
                series.PropertyChanged += progressChanged;
                try
                {
                    // adding the series to the geographic map
                    map.Series.Add(series);

                    var bounds = new Infragistics.Core.Rect(110, -45, 45, 35);
                    map.ZoomToGeographic(bounds);
                    await rendered.Task;
                }
                finally
                {
                    series.PropertyChanged -= progressChanged;
                }
            }
        //begin testing
        }
        finally
        {
            work.NotifyWorkCompleted(workChannel);
        }
        //end testing
    }
    //end eventHandler
}
