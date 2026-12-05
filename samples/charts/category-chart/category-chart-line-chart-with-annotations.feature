# Line chart of EnergyRenewableGeneration.America (thickness 2, circle markers), with one callout per year from
# EnergyRenewableGenerationCallouts at (Index, Value) labelled "<value> TWh". Its final value annotation (38) is not
# asserted: the chart computes its plot area margin, and the final value steps place annotations by the axis viewport.
Given the sample does not alter its data's casing
Then this category chart will have 1 visible series of Line type
Then this category chart will have xAxis labels matching the Year column of sample data named EnergyRenewableGeneration
Then this category chart will have yAxis title with 'TWh' text
When we are talking about the series at index 0
Then this series shapes will match the America column of sample data named EnergyRenewableGeneration within small tolerance
Then this series will have main shapes with thickness 2
Then this series will have markers with type Circle
When we are talking about the CalloutLayer layer
Then this callout layer will have annotations with the following properties:
  | X | Y | Label |
  | 0 | 19 | 19 TWh |
  | 1 | 24 | 24 TWh |
  | 2 | 28 | 28 TWh |
  | 3 | 26 | 26 TWh |
  | 4 | 38 | 38 TWh |
  | 5 | 31 | 31 TWh |
  | 6 | 19 | 19 TWh |
  | 7 | 52 | 52 TWh |
  | 8 | 50 | 50 TWh |
  | 9 | 34 | 34 TWh |
  | 10 | 38 | 38 TWh |
# The editor turns each annotation off: callouts and final values are unchecked, and the crosshairs set to None.
# Unchecking Markers takes the circle markers off the line.
When we click the 'Callouts' row in the property editor panel
Then this domain chart will not have a CalloutLayer annotation layer
When we click the 'Final Values' row in the property editor panel
Then this domain chart will not have a FinalValueLayer annotation layer
When we choose 'None' from the 'Crosshairs' row in the property editor panel
Then this domain chart will not have a CrosshairLayer annotation layer
When we click the 'Markers' row in the property editor panel
When we are talking about the series at index 0
Then this series will have no markers
