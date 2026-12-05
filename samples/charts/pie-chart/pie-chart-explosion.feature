# Explosion: EnergyMarketShare (MarketShare) with white outlines; view init moves Residential and Heating (slices 1 and 2)
# out by explodedRadius 0.2. Slice selection is off, so a click only toggles that slice's explosion; with the
# "Allow Multi-Slice Explosion" editor row unchecked, a click moves its slice out on its own. Company legend items.
Then this legend will have items with text: Cooling,Residential,Heating,Lighting,Other
Then this legend will be horizontal with these Labels:
  | Label |
  | Cooling |
  | Residential |
  | Heating |
  | Lighting |
  | Other |
# Gap: no step reads PieChart/DoughnutChart slices (WidgetManager.GetAnalyzers has no PieChart/DoughnutChart case).
# Wanted: Then this pie chart will have exploded slices: Residential,Heating  (exploded slice centers offset by 0.2 of the radius)
# Wanted: When the user clicks on the pie chart slice with label Cooling
# Wanted: Then this pie chart will have exploded slices: Cooling,Residential,Heating
# Wanted: When we click the 'Allow Multi-Slice Explosion' row in the property editor panel
# Wanted: When the user clicks on the pie chart slice with label Lighting
# Wanted: Then this pie chart will have exploded slices: Lighting
