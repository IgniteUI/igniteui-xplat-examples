# Row pinning: the onViewInit handler pins EmployeesSalesData items 2 and 4 to the top of the grid.
Given the sample uses offline images from DataGridOfflineImages
Then the grid will have pinned rows with the following values:
  | DataIndex |
  | 2         |
  | 4         |
# Star columns at their minimum widths can overflow the sample's width, so the trailing visible columns depend on the host's viewport.
Then this grid will have the header cells with the following text: Photo, First Name, Last Name, City, Country, Sales, Age, Birthday, Salary
