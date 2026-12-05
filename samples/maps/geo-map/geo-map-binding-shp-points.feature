# WorldCities point records are imported from .shp/.dbf and bound by longitude/latitude.
# ImportCompleted releases queued work after binding; no delay or render polling is needed.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81, so only cities inside it are asserted; Tokyo (lon 139.8) lies outside it.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name symbolSeries
Then this series will have markers with type Circle
Then this series will have markers with fill LightGray and outline Black
Then geographic symbol series named symbolSeries in map map will render markers at these locations within 1 pixels:
    | City      | Longitude           | Latitude           |
    | London    | -0.1779981255531311 | 51.487911224365234 |
    | New York  | -74.0999984741211   | 40.75              |
    | Sao Paulo | -46.62289810180664  | -23.5813045501709  |
