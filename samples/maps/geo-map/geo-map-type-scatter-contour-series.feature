# GeographicContourLineSeries over WorldTemperatures (isotherm points at 0, 10, 20 and 30 C): contour lines of
# thickness 4, colored through a ValueBrushScale (blue/green/orange/red at 50% alpha) over 0..30.
# The series is drawn from a triangulation computed after it first renders; the sample's hasQueuedWork waits for it.
# MapZoomWindowOnViewInit opens the map on world window (0.2, 0.1, 0.6, 0.6), roughly lon -108..108 and
# lat -58..81; the viewport's aspect ratio widens that along one axis, never narrows it.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name contourSeries
Then this series will have contours with 4 thickness
# The default LinearContourValueResolver produces 10 contour lines across the data range. Every level lies
# between the 0 C and 30 C isotherms, and 45 of the 57 points on the 30 C isotherm are inside the window, so
# each level still crosses it.
Then this series will have contours with 10 lines
