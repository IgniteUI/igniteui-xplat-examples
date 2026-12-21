//begin imports
using Infragistics.Controls.Charts;
using Infragistics.Controls.Maps;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Infragistics.Core.Graphics;
//end imports

public class MapBindingDataJsonPointsOnViewInit
{
    //begin eventHandler
    public class WorldPlaceJson
    {
        public string Name { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public double Pop { get; set; }
        public string Country { get; set; }
        public bool Cap { get; set; }
    }

    //WPF: System.Action
    public async void MapBindingDataJsonPointsOnViewInit()
    {
        //begin testing
        var work = Infragistics.Portable.GlobalQueuedWorkState.Instance;
        const string channel = "Sample.MapBindingDataJsonPointsOnViewInit.Load";
        work.NotifyWorkQueued(channel);
        //end testing
        //begin testing
        try
        {
        //end testing
        var map = CodeGenHelper.GetDescription<GeographicMapView>("content");
        var url = "https://static.infragistics.com/xplatform/data/WorldCities.json";
        using var client = new HttpClient();
        var json = await client.GetStringAsync(url);
        var array = JArray.Parse(json);
        var geoLocations = new List<WorldPlaceJson>();
        foreach (var item in array)
        {
            if (item.Value<bool>("cap") == false) continue;
            geoLocations.Add(new WorldPlaceJson
            {
                Name = item.Value<string>("name"),
                Lat = item.Value<double>("lat"),
                Lon = item.Value<double>("lon"),
                Pop = item.Value<double>("pop"),
                Country = item.Value<string>("country"),
                Cap = item.Value<bool>("cap")
            });
        }
        var series = new GeographicSymbolSeries
        {
            DataSource = geoLocations,
            LatitudeMemberPath = "Lat",
            LongitudeMemberPath = "Lon",
            MarkerBrush = new SolidColorBrush(Color.FromArgb((byte)(255), (byte)(255), (byte)(255), (byte)(255))),
            MarkerOutline = new SolidColorBrush(Color.FromArgb((byte)(255), (byte)(135), (byte)(5), (byte)(255))),
            Thickness = 1,
            MarkerType = MarkerType.Circle
        };
        map.Series.Add(series);
        //begin testing
        }
        finally { work.NotifyWorkCompleted(channel); }
        //end testing
    }
    //end eventHandler
}
