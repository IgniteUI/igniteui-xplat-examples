# One GeographicSymbolSeries of WorldCapitals (164 capitals) with Circle markers, a White fill and a DodgerBlue
# outline. Three property editor drop-downs restyle every marker series on the map: Marker Type, Marker Brush and
# Marker Outline.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81; the viewport's aspect ratio widens that along one axis, never narrows it. 153 of the 164 capitals
# lie inside the window; how many of the other 11 are drawn depends on how far the viewport widens it, so no
# count is asserted.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name CapitalsSeries
Then this series will have markers visible
Then this series will have markers with type Circle
Then this series will have markers with fill White and outline DodgerBlue
When we choose 'Diamond' from the 'Marker Type' row in the property editor panel
Then this series will have markers with type Diamond
When we choose 'Red' from the 'Marker Brush' row in the property editor panel
Then this series will have markers with fill Red and outline DodgerBlue
When we choose 'Black' from the 'Marker Outline' row in the property editor panel
Then this series will have markers with fill Red and outline Black
