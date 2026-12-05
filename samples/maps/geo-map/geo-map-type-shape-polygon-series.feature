# GeographicShapeSeries over world_countries_all.shp: country polygons with a black outline of thickness 0.5.
# The MapShapeAllianceStyling AssigningShapeStyle handler fills each country by its Alliance field (NATO
# rgb(32, 146, 252), SCO rgb(252, 32, 32), ARAB LEAGUE rgb(14, 194, 14), any other rgb(146, 146, 146)) and
# strokes every country black. Per-alliance fills cannot be targeted by an existing step (every fill step
# asserts all shapes alike); the handler's black stroke and the series thickness apply to all shapes.
# MapZoomWindowOnViewInit opens the map on the window {left: 0.2, top: 0.1, width: 0.6, height: 0.6}, the
# populated middle of the world (about 108W to 108E), so most countries stay in view.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name GeographicShapeSeries1
Then this series will have some visible shapes
Then this series will have main shapes with outline black
Then this series will have main shapes with thickness 0.5
