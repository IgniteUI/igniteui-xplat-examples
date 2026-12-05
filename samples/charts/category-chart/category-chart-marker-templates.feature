# Column chart of EnergyGenerationChange: one series per energy source over four locations, y axis fixed to -20..30
# every 10. Each series the chart makes is given a value marker template as it is added: a 12px white dot with a
# dark outline centred on the point, with the point's value as a percentage drawn above it (below it for negative
# changes). The label text is drawn by the template's render callback and is not part of the exported visual data,
# so the steps check that every series draws its templated markers and that each is centred on its point.
Then this category chart will have 5 visible series of Column type
Then this category chart will have xAxis labels matching the Location column of sample data named EnergyGenerationChange
When we are talking about the series at index 0
Then this series shapes will match the Solar column of sample data named EnergyGenerationChange within small tolerance
Then this series will have markers visible
Then this series markers will be centered on their positions
When we are talking about the series at index 1
Then this series shapes will match the Coal column of sample data named EnergyGenerationChange within small tolerance
Then this series will have markers visible
Then this series markers will be centered on their positions
When we are talking about the series at index 2
Then this series shapes will match the Hydropower column of sample data named EnergyGenerationChange within small tolerance
Then this series will have markers visible
Then this series markers will be centered on their positions
When we are talking about the series at index 3
Then this series shapes will match the Wind column of sample data named EnergyGenerationChange within small tolerance
Then this series will have markers visible
Then this series markers will be centered on their positions
When we are talking about the series at index 4
Then this series shapes will match the Nuclear column of sample data named EnergyGenerationChange within small tolerance
Then this series will have markers visible
Then this series markers will be centered on their positions
When we are talking about the axis with name yAxis
Then this axis range will have a minimum value of -20 and a maximum value of 30
Then this axis will have labels visible with these values: 30, 20, 10, 0, -10, -20
