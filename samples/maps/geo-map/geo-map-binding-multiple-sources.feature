# Three series over three in-code data sources: WorldFlights routes (lineSeries), 30-degree meridians/parallels
# (gridSeries, from WorldGridlines) and WorldAirports locations (symbolSeries). The flights and airports are
# picked at random by WorldConnections.Init, so counts are not asserted; styling comes from the sample JSON.
# MapZoomWindowOnViewInit opens the map on the world window (0.2, 0.1, 0.6, 0.6), which leaves the styling unchanged.
# MapBindingMultipleSourcesTooltipsOnViewInit gives each series a tooltip of its own (a flight's cities, distance,
# duration and passengers; a gridline's degree; an airport's city, country, population and flights). Their content
# is random for the flights and airports, and how a tooltip's rows read back as text differs by platform, so the
# tooltips are not asserted.
Given the sample uses offline imagery responses from MapOfflineImageryResponse
When we are talking about the series with name lineSeries
# Alpha 0.05 is 12.75/255; the product and the test brush parser agree on it.
Then this series will have main shapes with outline rgba(196,14,14,0.05)
Then this series will have main shapes with thickness 4
When we are talking about the series with name gridSeries
Then this series will have main shapes with outline Gray
Then this series will have main shapes with thickness 1
When we are talking about the series with name symbolSeries
Then this series will have markers with type Circle
Then this series will have markers with fill #aad3df and outline rgb(73,73,73)
