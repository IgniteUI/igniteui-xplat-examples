# Toolbar targeting a DataChart with three line series (America, Europe, China of CountryRenewableElectricity) exposes
# the built-in Zoom/Analyze/Copy menus, and its Analyze tools add layers to the chart.
Given the sample does not alter its data's casing
Then the toolbar will have the following action names:
  | Name        |
  | ZoomMenu    |
  | AnalyzeMenu |
  | CopyMenu    |
When we simulate a click on toolbar action path "AnalyzeMenu"
Then the toolbar action "ShowCrosshairs" will not be checked
And this domain chart will not have a crosshair layer
When we simulate scrolling toolbar action path "AnalyzeMenu" to "ShowCrosshairs"
When we simulate a click on toolbar action path "AnalyzeMenu, ShowCrosshairs"
Then the toolbar action "ShowCrosshairs" will be checked
And this domain chart will have a crosshair layer
# Series averages of CountryRenewableElectricity: America 359/11 = 32.64, Europe 599/11 = 54.45, China 703/11 = 63.91.
When we simulate scrolling toolbar action path "AnalyzeMenu" to "SeriesAvg"
When we simulate a click on toolbar action path "AnalyzeMenu, SeriesAvg"
Then this domain chart will have value overlays with the following properties:
  | Orientation | Value |
  | Horizontal  | 32.64 |
  | Horizontal  | 54.45 |
  | Horizontal  | 63.91 |
