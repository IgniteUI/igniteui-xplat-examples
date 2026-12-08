# User annotations enabled on a three-line renewable-electricity chart with a toolbar; the plotted lines are the annotation targets.
# Creating a user annotation through the toolbar has no step today (see report); the chart it annotates is asserted here.
Given the sample does not alter its data's casing
When we are talking about the axis with name xAxis
# With no interval set, a category axis with measured labels shows up to 11 of them, so all 11 years fit.
Then this axis will have labels visible with these values: 2009, 2010, 2011, 2012, 2013, 2014, 2015, 2016, 2017, 2018, 2019
When we are talking about the axis with name yAxis
Then this axis title will display text 'TWh'
When we are talking about the series with name lineSeries1
Then this series shapes will match the America column of sample data named CountryRenewableElectricity within small tolerance
When we are talking about the series with name lineSeries2
Then this series shapes will match the Europe column of sample data named CountryRenewableElectricity within small tolerance
When we are talking about the series with name lineSeries3
Then this series shapes will match the China column of sample data named CountryRenewableElectricity within small tolerance
