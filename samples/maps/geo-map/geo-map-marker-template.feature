# Country locations (WorldCountries, 241 items, X/Y = lon/lat) as a GeographicSymbolSeries with white markers
# outlined #7D73E6 and Fade marker collision avoidance (overlapping markers are faded, not dropped); a property
# editor drop-down switches the series' marker collision avoidance.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81; the viewport's aspect ratio widens that along one axis, never narrows it, so how many countries
# fall outside it is not fixed and no count is asserted.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name CountriesSeries
Then this series will have markers visible
# Faded markers report the configured fill and outline.
Then this series will have markers with fill White and outline #7D73E6
# With collision avoidance off every marker in view is drawn as configured.
When we choose 'None' from the 'Marker Collision Avoidance' row in the property editor panel
Then this series will have markers visible
Then this series will have markers with fill White and outline #7D73E6
