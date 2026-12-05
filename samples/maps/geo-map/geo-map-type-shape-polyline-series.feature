# GeographicPolylineSeries over AmericanRoads.shp. The MapShapeRoadCountryStyling AssigningShapeStyle handler
# draws highways (RoadType 1) and roads (RoadType 2) in their country's colour (CAN rgba(252, 32, 32, 0.9),
# USA rgba(3, 121, 231, 0.9), MEX rgba(14, 194, 14, 0.9)) and gives every other record opacity 0. It sets a
# stroke thickness of 2 on every record, so that is the one style all shapes share; per-country strokes
# cannot be targeted by an existing step (every outline step asserts all shapes alike).
# MapZoomWindowRoadsOnViewInit opens the map on the window {left: 0.195, top: 0.325, width: 0.2, height: 0.1}
# (about 110W to 38W, 26N to 53N), which holds most of the USA's road network, so roads stay in view.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name GeographicPolylineSeries1
Then this series will have some visible shapes
Then this series will have main shapes with thickness 2
