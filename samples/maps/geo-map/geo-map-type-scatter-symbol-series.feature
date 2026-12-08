# Two GeographicSymbolSeries of circle markers: WorldCities (606 cities) white with a Gray outline and
# WorldCapitals (164 capitals) white with an rgb(32,146,252) outline.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81; the viewport's aspect ratio widens that along one axis, never narrows it.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name CitiesSeries
Then this series will have markers with type Circle
Then this series will have markers with fill White and outline Gray
# 483 of the 606 cities lie inside the window, which still exceeds the default MaximumMarkers, so 400
# markers are rendered.
Then this series will have 400 markers
When we are talking about the series with name CapitalsSeries
# 153 of the 164 capitals lie inside the window; how many of the other 11 are drawn depends on how far the
# viewport widens it, so no count is asserted.
Then this series will have markers visible
Then this series will have markers with type Circle
Then this series will have markers with fill White and outline rgb(32,146,252)
