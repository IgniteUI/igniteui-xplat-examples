# ScatterAreaSeries: ScatterMagneticFieldData (11x11 grid, Z = cos(x) + cos(y)) coloured by a CustomPaletteColorScale (-2..2, HSV).
# Pixel colours cannot be asserted: "this series will contain single pixel colors at these locations" is Inconclusive (bug 244815); see report.
# The series is drawn from a triangulation computed after it first renders; the sample's hasQueuedWork waits for it.
When we are talking about the axis with name xAxis1
Then this axis title will display text 'Longitude'
Then this axis will have labels visible with these values: -180, -150, -120, -90, -60, -30, 0, 30, 60, 90, 120, 150, 180
When we are talking about the axis with name yAxis1
Then this axis title will display text 'Latitude'
Then this axis will have labels visible with these values: 90, 60, 30, 0, -30, -60, -90
When we are talking about the series with name series
Then this series will have some visible pixels
# The editor re-ranges and re-interpolates the colour scale; the series keeps drawing through each change.
When we move the 'Minimum' slider in the property editor panel to -4
When we move the 'Maximum' slider in the property editor panel to 4
When we choose 'InterpolateRGB' from the 'Scale Mode' row in the property editor panel
When we are talking about the series with name series
Then this series will have some visible pixels
