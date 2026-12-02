# Japanese-localized headers and group display names; grouped by Country (国) then Income (所得), shown in one combined group header row, the default display mode.
# Star columns at their minimum widths can overflow the sample's width, so the trailing visible columns depend on the host's viewport.
Given the sample uses offline images from DataGridOfflineImages
Then this grid will have the header cells with the following text: 写真, 名前, 売上高, 給料, 年齢, 生年月日, 国旗, 住所, 電話, 所得
# The summaryScope Root summary row is not exported as the first visible row.
Then the visible rows will be in this order: GroupHeader, Item
# The first Country group in ascending order is Canada, and its first Income group is Average.
Then the visible rows at the following positions will have this text:
  | Position | Text      |
  | 1        | 国: Canada, 所得: Average |
