namespace Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // The handlers of the whole MAUI product, as the project references the whole product.
            .UseInfragisticsDataVisualization()
            .UseInfragisticsCharts()
            .UseInfragisticsSparkline()
            .UseInfragisticsTreeMap()
            .UseInfragisticsGauges()
            .UseInfragisticsInputs()
            .UseInfragisticsLayouts()
            .UseInfragisticsGrids()
            .UseInfragisticsMaps()
            .UseInfragisticsDashboards()
            .UseInfragisticsZoomSlider();

        return builder.Build();
    }
}
