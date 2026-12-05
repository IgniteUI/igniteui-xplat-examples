# Column chart of CityTemperatureData (NewYork, LosAngeles by Month) with series highlighting enabled and highlighting
# mode and behavior Auto: a series with highlighting enabled resolves Auto to BrightenSpecific, so hovering the New York
# JUL column brightens that column only (palette #8BDC5C); Los Angeles (#8961A9) keeps its fill.
Given the sample does not alter its data's casing
Then this category chart will have 2 visible series of Column type
Then this category chart will have xAxis labels matching the Month column of sample data named CityTemperatureData
Then this legend will have items with text: New York,Los Angeles
When we are talking about the series at index 0
Then this series shapes will match the NewYork column of sample data named CityTemperatureData within small tolerance
When we are talking about the series at index 1
Then this series shapes will match the LosAngeles column of sample data named CityTemperatureData within small tolerance
When we are talking about the series at index 0
When the user hovers slightly below the category point with label JUL
Then this series will have main shapes with label JUL bright filled #8BDC5C and bright outline #8BDC5C
Then this series will have labeled shapes with fill #8BDC5C and outline #8BDC5C at the following labels: JAN,FEB,MAR,APR,MAY,JUN,AUG,SEP,OCT,NOV,DEC
When we are talking about the series at index 1
Then this series will have main shapes with fill #8961A9
# "Highlight Target" picks one target at a time: Category adds the category highlight and takes series highlighting
# away, Item swaps the category highlight for the item highlight, and None leaves nothing to highlight.
When we choose 'Category' from the 'Highlight Target' row in the property editor panel
Then this domain chart will have a CategoryHighlightLayer annotation layer
Then this domain chart will not have a CategoryItemHighlightLayer annotation layer
When we choose 'Item' from the 'Highlight Target' row in the property editor panel
Then this domain chart will have a CategoryItemHighlightLayer annotation layer
Then this domain chart will not have a CategoryHighlightLayer annotation layer
When we choose 'None' from the 'Highlight Target' row in the property editor panel
Then this domain chart will not have a CategoryHighlightLayer annotation layer
Then this domain chart will not have a CategoryItemHighlightLayer annotation layer
When we are talking about the series at index 0
When the user hovers slightly below the category point with label JUL
Then this series will have labeled shapes with fill #8BDC5C and outline #8BDC5C at the following labels: JAN,FEB,MAR,APR,MAY,JUN,JUL,AUG,SEP,OCT,NOV,DEC
