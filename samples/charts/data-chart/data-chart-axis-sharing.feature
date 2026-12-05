# Axis sharing: one category x axis (StockTesla dates) shared by a Volume column series on the left 'Trade Volume' axis
# (abbreviated, no gridlines) and a candlestick price series on the right 'Stock Price ($)' axis.
# Each y axis is ranged so its series keeps to its own band: the volume axis runs to four times the highest volume, so
# the columns stay in the bottom quarter, and the price axis starts below zero, so the candles stay above them.
Given the sample does not alter its data's casing
Then this chart will have a subtitle with attributes:
  | Text |
  | Stock Prices and Trade Volume |
When we are talking about the series with name volumeSeries
Then this series shapes will match the Volume column of sample data named StockTesla within small tolerance
When we are talking about the axis with name yAxisRight
When we are talking about the series with name stockSeries
Then this series shapes will match these plotted OHLC values in visual order:
  | Label | Open | High | Low | Close |
  | 2019-01-10 | 20.4 | 23 | 19.8 | 23 |
  | 2019-01-22 | 22.8 | 23.5 | 19.7 | 19.9 |
  | 2020-05-12 | 46.7 | 56.2 | 46.5 | 54 |
  | 2022-03-02 | 278 | 296.6 | 233.3 | 293.3 |
  | 2025-04-28 | 243.5 | 294.9 | 222.8 | 285.9 |
When we are talking about the axis with name yAxisRight
Then this axis title will display text 'Stock Price ($)'
Then this axis range will have a minimum value of -250 and a maximum value of 500
Then this axis will contain a labels for -250, 0, 250, 500
When we are talking about the axis with name yAxisLeft
Then this axis title will display text 'Trade Volume'
Then this axis will have major gridlines with thickness 0
Then this axis range will have a minimum value of 0 and a maximum value of 15000000000
# The volume axis is labelled every 5B, abbreviated.
Then this axis will contain a labels for 0, 5B, 10B, 15B
