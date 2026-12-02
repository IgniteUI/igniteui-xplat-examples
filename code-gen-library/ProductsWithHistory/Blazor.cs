namespace Infragistics.Samples
{
    //begin data
    using System;
    using System.Collections.Generic;

    public class ProductsWithHistory : List<ProductWithHistory>
    {
        public ProductsWithHistory()
        {
            // What this data set draws from.
            Func<double> nextDouble = new Random().NextDouble;
            var today = DateTime.Today;
            //begin testing
            // The test hosts install a seeded randomness source, so that every run on every platform
            // generates the same data, on the same date.
            var source = TestRandomness.Instance.TestRandomnessSource;
            if (source != null)
            {
                nextDouble = source.GetGenerator("ProductsWithHistory").NextDouble;
                today = new DateTime(2025, 1, 1);
            }
            //end testing
            int Next(int min, int max) => min + (int)(nextDouble() * (max - min));

            var names = new[] { "Intel CPU", "AMD CPU", "Nvidia GPU", "Samsung SSD", "LG Monitor" };
            for (var i = 0; i < 20; i++)
            {
                var price = Math.Round(100 + nextDouble() * 800, 2);
                var orderHistory = new List<ProductWeeklySale>();
                var returnRate = new List<ProductWeeklyBalance>();
                for (var week = 0; week < 26; week++)
                {
                    orderHistory.Add(new ProductWeeklySale { Sold = Next(0, 101), Week = week });
                    returnRate.Add(new ProductWeeklyBalance { Balance = Next(-100, 101), Week = week });
                }
                Add(new ProductWithHistory
                {
                    ProductID = (20 - i).ToString("D2"),
                    ProductName = names[i % names.Length],
                    ProductPrice = price,
                    OrderCount = Next(4, 31),
                    OrderHistory = orderHistory,
                    ReturnRate = returnRate,
                    OrderDate = today.AddDays(-i),
                    Status = i % 3 == 0 ? "Packing" : i % 3 == 1 ? "Shipped" : "Delivered"
                });
            }
        }
    }

    public class ProductWithHistory
    {
        public string CountryFlag { get; set; }
        public string CountryName { get; set; }
        public double Margin { get; set; }
        public double OrderCount { get; set; }
        public List<ProductWeeklySale> OrderHistory { get; set; }
        public double OrderShipped { get; set; }
        public double OrderValue { get; set; }
        public DateTime OrderDate { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public double ProductPrice { get; set; }
        public double Profit { get; set; }
        public List<ProductWeeklyBalance> ReturnRate { get; set; }
        public string Status { get; set; }
    }

    public class ProductWeeklySale
    {
        public double Sold { get; set; }
        public double Week { get; set; }
    }

    public class ProductWeeklyBalance
    {
        public double Balance { get; set; }
        public double Week { get; set; }
    }
    //end data
}
