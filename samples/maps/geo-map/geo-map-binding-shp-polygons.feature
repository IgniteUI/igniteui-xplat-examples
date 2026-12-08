# WorldCountries.shp bound declaratively through a ShapeDataSource to a GeographicShapeSeries:
# translucent gray fill rgba(146,146,146,0.3), black outline, thickness 1.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6); shapes crossing it stay visible.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name GeographicShapeSeries1
Then this series will have some visible shapes
Then this series will have main shapes with fill rgba(146,146,146,0.3)
Then this series will have main shapes with outline Black
Then this series will have main shapes with thickness 1
