# Explicitly declared columns over EmployeesSalesData (headers default to the field names); ID is the generated key 1001 + row index.
Given the sample uses offline images from DataGridOfflineImages
Then this grid will have the header cells with the following text: ID, Name, Street, City, Photo, Birthday, Salary
Then this grid will have data cells with these values in the visible rows:
  | ID        |
  | 1001      |
  | 1002      |
  | 1003      |
  | 1004      |
