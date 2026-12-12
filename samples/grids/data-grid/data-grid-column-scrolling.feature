# Twelve columns wider than the grid scroll horizontally; scrolling to the last column moves ID out of view.
Given the sample uses offline images from DataGridOfflineImages
Then this grid will have the header cells with the following text: ID, FirstName, LastName, Birthday, Age, CountryFlag, Street, City
Then this grid will have data cells with these values in the visible rows:
  | ID   |
  | 1001 |
  | 1002 |
  | 1003 |
When we scroll the grid so that column 12 is visible
# The visible set after scrolling depends on the host's viewport width.
Then this grid will have the header cells with the following text: Age, CountryFlag, Street, City, Country, Salary, Sales, Salary
