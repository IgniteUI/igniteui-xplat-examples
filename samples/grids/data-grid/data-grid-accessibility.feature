# Accessible data grid: explicitly defined columns over ProductOrders, headers from headerText (field name where none is set).
# ProductOrders is generated with an unseeded Random, so cell values are not asserted until the sample can be bound to a mock data source.
Given the sample uses offline images from DataGridOfflineImages
Then this grid will have the header cells with the following text: ID, Product, Country, Price, Orders, Order Value, Order Date, Margin, Profit
