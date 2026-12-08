# The overview: a bubble chart of GDP against population (high and low income countries), with an overview
# chart of the same data under it and a zoom slider over the overview that drives the main chart's window.
# The slider configures thumb callouts and a resizable zoom-range window.
Then zoom slider named zoomSlider will have thumb callouts enabled
And zoom slider named zoomSlider will have window 0, 0, 1, 1
When the user moves zoom slider named zoomSlider to window 0.2, 0, 0.5, 1
Then zoom slider named zoomSlider will have window 0.2, 0, 0.5, 1
And zoom slider named zoomSlider will have thumb callouts enabled
When the user moves zoom slider named zoomSlider to window 0.6, 0, 0.25, 1
Then zoom slider named zoomSlider will have window 0.6, 0, 0.25, 1
And zoom slider named zoomSlider will have thumb callouts enabled
# Zooming the main chart moves the slider's range with it, and fits the chart's vertical window to the GDP of
# the countries whose population is in view (both axes are logarithmic: 10K-10B people, $100M-$100T).
When we are talking about the chart named mainChart
When we are talking about the series with name mainHighIncomeSeries
Then this chart will have a window rect of 0,0,1,1
When the user zooms the chart to window 0.55,0,0.3,1
Then zoom slider named zoomSlider will have window 0.55, 0, 0.3, 1
And this chart will have a window rect of 0.55,0.08155,0.3,0.63602
When the user zooms the chart to window 0.2,0,0.4,1
Then zoom slider named zoomSlider will have window 0.2, 0, 0.4, 1
And this chart will have a window rect of 0.2,0.23993,0.4,0.73998
# Zoomed all the way out again, the chart shows its full height.
When the user zooms the chart to window 0,0,1,1
Then zoom slider named zoomSlider will have window 0, 0, 1, 1
And this chart will have a window rect of 0,0,1,1
