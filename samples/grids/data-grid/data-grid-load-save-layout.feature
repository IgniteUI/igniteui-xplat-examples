# Layout save/load demo: grid grouped by Country then Income (Combined headers, group summaries at the top) with a "Sales Team" toolbar.
# summaryScope is Root, so the groups have no summary rows of their own.
Given the sample uses offline images from DataGridOfflineImages
Then the visible rows will be in this order: GroupHeader, Item
# Star columns at their minimum widths can overflow the sample's width, so the trailing visible columns depend on the host's viewport.
Then this grid will have the header cells with the following text: Photo, Name, Sales, Salary, Address, Country, Date of Birth, Income, Age
