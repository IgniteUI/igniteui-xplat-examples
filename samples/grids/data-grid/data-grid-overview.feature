# Overview: "Sales Team" toolbar, grouped by Country and Income with Combined group headers and root summaries.
# The summaryScope Root summary row is not exported as the first visible row.
Given the sample uses offline images from DataGridOfflineImages
Then the visible rows will be in this order: GroupHeader, Item
# Star columns at their minimum widths can overflow the sample's width, so the trailing visible columns depend on the host's viewport.
Then this grid will have the header cells with the following text: Photo, Name, Sales, Salary, Age, Date of Birth, Country, Address, Phone, Income
When we are talking about the column named Age
Then all of the cells in this column appear to be aligned to the center horizontally
