# Selection: selectionMode Single over EnergyMarketShare (MarketShare); the selected slice gets fill #8F8F8F, a white
# stroke of thickness 2 and opacity 1. View init selects the Lighting slice (data item 3); a click selects a slice
# and a second click on it deselects it.
Then this legend will have items with text: Cooling,Residential,Heating,Lighting,Other
Then this legend will be horizontal with these Labels:
  | Label |
  | Cooling |
  | Residential |
  | Heating |
  | Lighting |
  | Other |
# Gap: no step reads PieChart/DoughnutChart slices (WidgetManager.GetAnalyzers has no PieChart/DoughnutChart case).
# Wanted: Then this pie chart will have selected slices: Lighting  (fill #8F8F8F, white stroke thickness 2, opacity 1)
# Wanted: When the user clicks on the pie chart slice with label Heating
# Wanted: Then this pie chart will have selected slices: Heating
# Wanted: When the user clicks on the pie chart slice with label Heating
# Wanted: Then this pie chart will have no selected slices
