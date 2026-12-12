# DataGridToolbar "Global Sales" with its column chooser; ID, Product and Price start hidden (isHidden) so the grid opens on Country.
Given the sample uses offline images from DataGridOfflineImages
Then the column chooser will indicate 3 are columns hidden
Then this grid will have the header cells with the following text: Country, Orders, Order Value, Order Date, Margin, Profit, Status
When we are talking about the column named Margin
Then all of the cells in this column appear to be aligned to the center horizontally
When we are talking about the column named Order Date
Then all of the cells in this column appear to be aligned to the right horizontally
