# Two TrendLineLayers (logarithmic and cubic fit, period 10) over the Europe line series, both listed in the DataLegend.
Given the sample does not alter its data's casing
When we are talking about the axis with name xAxis
# With no interval set, a category axis with measured labels shows up to 11 of them, so all 11 years fit.
Then this axis will have labels visible with these values: 2009, 2010, 2011, 2012, 2013, 2014, 2015, 2016, 2017, 2018, 2019
When we are talking about the series with name lineSeries1
Then this series shapes will match the Europe column of sample data named CountryRenewableElectricity within small tolerance
Then this series will have markers with type Circle
When we are talking about the series with name trendLine1
Then this series will have a trendline with some visible points
When we save trendline shape of this layer
When we are talking about the series with name trendLine2
Then this series will have a trendline with some visible points
Then this layer will have a trendline with different shape than the saved trendline
# The legend lists the series and both trend layers by title; the sample makes their value column transparent.
Then this data legend will have data rows with the following values:
  | C1-Text                               | C2-TextColor | RowType |
  | European Renewable Energy (2009-2018) | [NULL]       | Header  |
  | EU Energy                             | transparent  | Series  |
  | Logarithmic Trend                     | transparent  | Series  |
  | Cubic Trend                           | transparent  | Series  |
