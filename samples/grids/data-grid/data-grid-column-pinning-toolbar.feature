# ID, FirstName and LastName are pinned Left (changeable via the DataGridToolbar column pinning UI); after scrolling to the last column the pinned ID values stay in view.
Given the sample uses offline images from DataGridOfflineImages
Then this grid will have the header cells with the following text: ID, FirstName, LastName, Birthday, Age, CountryFlag, Street, City
Then this grid will have data cells with these values in the visible rows:
  | ID   |
  | 1001 |
  | 1002 |
  | 1003 |
When we scroll the grid so that column 12 is visible
Then this grid will have data cells with these values in the visible rows:
  | ID   |
  | 1001 |
  | 1002 |
  | 1003 |
