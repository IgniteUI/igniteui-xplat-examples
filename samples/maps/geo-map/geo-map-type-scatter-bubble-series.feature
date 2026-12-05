# GeographicProportionalSymbolSeries (bubble map) over WorldCities: circle markers sized by Population through a
# SizeScale 4..60 and filled by Population through a ValueBrushScale (green/orange/red, 0..30), outline
# rgba(0,0,0,0.3). Per-bubble fills are interpolated by the scale, so only the marker type is asserted per marker.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81; the viewport's aspect ratio widens that along one axis, never narrows it.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name WorldCitiesSeries
Then this series will have markers with type Circle
# 483 of the 606 cities lie inside the window, which still exceeds the default MaximumMarkers, so 400
# markers are rendered.
Then this series will have 400 markers
