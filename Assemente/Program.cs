using System.Collections.Generic;

namespace Assemente
{
    using System.Collections.Generic;

    public class Product
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }
    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }
    public class Customer
    {
        public string CompanyName { get; set; }
        public string Region { get; set; }   // e.g., "WA"
        public string City { get; set; }     // e.g., "Washington"
        public List<Order> Orders { get; set; } = new();
    

    public static List<Product> ProductList = new()
        {
            new Product { ProductName = "Milk",   Category = "Dairy",    UnitPrice = 12.50m, UnitsInStock = 20 },
            new Product { ProductName = "Cheese", Category = "Dairy",    UnitPrice = 30.00m, UnitsInStock = 0  },
            new Product { ProductName = "Bread",  Category = "Bakery",   UnitPrice = 10.00m, UnitsInStock = 15 },
            new Product { ProductName = "Apple",  Category = "Fruits",   UnitPrice = 5.00m,  UnitsInStock = 50 },
            new Product { ProductName = "Juice",  Category = "Beverage", UnitPrice = 9.99m,  UnitsInStock = 7  },
            new Product { ProductName = "Water",  Category = "Beverage", UnitPrice = 3.50m,  UnitsInStock = 100}
        };

        public static List<Customer> CustomerList = new()
        {
            new Customer
            {
                CompanyName = "Contoso LLC",
                Region = "WA",
                City = "Seattle",
                Orders = new List<Order>
                {
                    new Order { OrderID = 1001, OrderDate = DateTime.Today.AddDays(-12), Total = 120.00m },
                    new Order { OrderID = 1002, OrderDate = DateTime.Today.AddDays(-8),  Total = 300.00m },
                    new Order { OrderID = 1003, OrderDate = DateTime.Today.AddDays(-3),  Total =  90.00m },
                }
            },
            new Customer
            {
                CompanyName = "Northwind Traders",
                Region = "CA",
                City = "Los Angeles",
                Orders = new List<Order>
                {
                    new Order { OrderID = 2001, OrderDate = DateTime.Today.AddDays(-20), Total = 450.50m }
                }
            },
            new Customer
            {
                CompanyName = "Tailspin Toys",
                Region = "WA",
                City = "Washington",
                Orders = new List<Order>
                {
                    new Order { OrderID = 3001, OrderDate = DateTime.Today.AddDays(-5),  Total =  60.00m },
                    new Order { OrderID = 3002, OrderDate = DateTime.Today.AddDays(-2),  Total = 150.00m },
                    new Order { OrderID = 3003, OrderDate = DateTime.Today.AddDays(-1),  Total = 200.00m },
                    new Order { OrderID = 3004, OrderDate = DateTime.Today,              Total =  75.00m },
                }
            } };


        void Main(string[] args)
        {
            var products = ListGenerators.ProductList;
            var customers = ListGenerators.CustomerList;


            string dictPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dictionary_english.txt");
            string[] words = LoadWords(dictPath);

            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            #region LINQ - Aggregate Operators

            #region 1. Count odd numbers in array
            {
                int oddCount = arr.Count(n => n % 2 != 0);
                Console.WriteLine($"[Agg-1] Odd numbers count = {oddCount}");
            }
            #endregion

            #region 2. Customers and how many orders each has
            {
                var q = from c in customers
                        select new { Name = c.CompanyName, OrdersCount = (c.Orders == null ? 0 : c.Orders.Count()) };

                Console.WriteLine("[Agg-2] Customers -> Orders count");
                foreach (var x in q) Console.WriteLine($"  {x.Name} => {x.OrdersCount}");
            }
            #endregion

            #region 3. Categories and how many products each has
            {
                var q = from p in products
                        group p by p.Category into g
                        select new { Category = g.Key, Count = g.Count() };

                Console.WriteLine("[Agg-3] Category -> Products count");
                foreach (var x in q) Console.WriteLine($"  {x.Category} => {x.Count}");
            }
            #endregion

            #region 4. Total of numbers in array
            {
                int sum = arr.Sum();
                Console.WriteLine($"[Agg-4] Sum = {sum}");
            }
            #endregion

            #region 5. Total number of characters of all words in dictionary
            {
                int totalChars = words.Sum(w => w.Length);
                Console.WriteLine($"[Agg-5] Total chars = {totalChars}");
            }
            #endregion

            #region 6. Length of shortest word in dictionary
            {
                int minLen = words.Any() ? words.Min(w => w.Length) : 0;
                Console.WriteLine($"[Agg-6] Shortest word length = {minLen}");
            }
            #endregion

            #region 7. Length of longest word in dictionary
            {
                int maxLen = words.Any() ? words.Max(w => w.Length) : 0;
                Console.WriteLine($"[Agg-7] Longest word length = {maxLen}");
            }
            #endregion

            #region 8. Average length of words in dictionary
            {
                double avgLen = words.Any() ? words.Average(w => w.Length) : 0.0;
                Console.WriteLine($"[Agg-8] Average word length = {avgLen:F2}");
            }
            #endregion

            #region 9. Total units in stock for each product category
            {
                var q = from p in products
                        group p by p.Category into g
                        select new { Category = g.Key, TotalUnitsInStock = g.Sum(p => p.UnitsInStock) };

                Console.WriteLine("[Agg-9] Category -> Total UnitsInStock");
                foreach (var x in q) Console.WriteLine($"  {x.Category} => {x.TotalUnitsInStock}");
            }
            #endregion

            #region 10. Cheapest price among each category's products
            {
                var q = from p in products
                        group p by p.Category into g
                        select new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) };

                Console.WriteLine("[Agg-10] Category -> Min UnitPrice");
                foreach (var x in q) Console.WriteLine($"  {x.Category} => {x.MinPrice:C}");
            }
            #endregion

            #region 11. Products with the cheapest price in each category (Use let)
            {
                var q = from p in products
                        group p by p.Category into g
                        let minPrice = g.Min(p => p.UnitPrice)
                        select new
                        {
                            Category = g.Key,
                            CheapestProducts = g.Where(p => p.UnitPrice == minPrice)
                        };

                Console.WriteLine("[Agg-11] Category -> Cheapest Products");
                foreach (var cat in q)
                {
                    Console.WriteLine($"  {cat.Category}:");
                    foreach (var p in cat.CheapestProducts)
                        Console.WriteLine($"    {p.ProductName} ({p.UnitPrice:C})");
                }
            }
            #endregion

            #region 12. Most expensive price among each category's products
            {
                var q = from p in products
                        group p by p.Category into g
                        select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };

                Console.WriteLine("[Agg-12] Category -> Max UnitPrice");
                foreach (var x in q) Console.WriteLine($"  {x.Category} => {x.MaxPrice:C}");
            }
            #endregion

            #region 13. Products with the most expensive price in each category
            {
                var q = from p in products
                        group p by p.Category into g
                        let maxPrice = g.Max(p => p.UnitPrice)
                        select new
                        {
                            Category = g.Key,
                            MostExpensive = g.Where(p => p.UnitPrice == maxPrice)
                        };

                Console.WriteLine("[Agg-13] Category -> Most Expensive Products");
                foreach (var cat in q)
                {
                    Console.WriteLine($"  {cat.Category}:");
                    foreach (var p in cat.MostExpensive)
                        Console.WriteLine($"    {p.ProductName} ({p.UnitPrice:C})");
                }
            }
            #endregion

            #region 14. Average price of each category's products
            {
                var q = from p in products
                        group p by p.Category into g
                        select new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) };

                Console.WriteLine("[Agg-14] Category -> Avg UnitPrice");
                foreach (var x in q) Console.WriteLine($"  {x.Category} => {x.AvgPrice:C}");
            }
            #endregion

            #endregion

            #region LINQ - Set Operators

            #region 1. Unique Category names from Product List
            {
                var uniqueCats = products.Select(p => p.Category).Distinct();
                Console.WriteLine("[Set-1] Unique Categories:");
                foreach (var c in uniqueCats) Console.WriteLine($"  {c}");
            }
            #endregion

            #region 2. Unique first letter from both product and customer names
            {
                var letters = products.Select(p => p.ProductName.First())
                                      .Union(customers.Select(c => c.CompanyName.First()))
                                      .Distinct()
                                      .OrderBy(ch => ch);
                Console.WriteLine("[Set-2] Unique first letters (products ∪ customers):");
                Console.WriteLine($"  {string.Join(", ", letters)}");
            }
            #endregion

            #region 3. Common first letter from both product and customer names
            {
                var common = products.Select(p => p.ProductName.First())
                                     .Intersect(customers.Select(c => c.CompanyName.First()))
                                     .OrderBy(ch => ch);
                Console.WriteLine("[Set-3] Common first letters (products ∩ customers):");
                Console.WriteLine($"  {string.Join(", ", common)}");
            }
            #endregion

            #region 4. First letters of product names not in customer names
            {
                var diff = products.Select(p => p.ProductName.First())
                                   .Except(customers.Select(c => c.CompanyName.First()))
                                   .OrderBy(ch => ch);
                Console.WriteLine("[Set-4] Product initials not in customers:");
                Console.WriteLine($"  {string.Join(", ", diff)}");
            }
            #endregion

            #endregion

            #region LINQ - Element Operators

            #region 1. First Product out of Stock
            {
                var firstOut = products.FirstOrDefault(p => p.UnitsInStock == 0);
                Console.WriteLine("[Elem-1] First out-of-stock product:");
                Console.WriteLine(firstOut != null
                    ? $"  {firstOut.ProductName} (Cat: {firstOut.Category})"
                    : "  None");
            }
            #endregion

            #region 2. First product with Price > 1000 (or null)
            {
                var pricey = products.FirstOrDefault(p => p.UnitPrice > 1000m);
                Console.WriteLine("[Elem-2] First product with price > 1000:");
                Console.WriteLine(pricey != null
                    ? $"  {pricey.ProductName} ({pricey.UnitPrice:C})"
                    : "  None");
            }
            #endregion

            #endregion

            #region LINQ - Partitioning Operators

            #region 1. First 3 orders from customers in Washington
            {
                var ordersWA = from c in customers
                               where IsWashington(c)
                               from o in (c.Orders ?? Enumerable.Empty<Order>())
                               select new { c.CompanyName, Order = o };

                var first3 = ordersWA.Take(3);
                Console.WriteLine("[Part-1] First 3 orders from Washington customers:");
                foreach (var x in first3)
                    Console.WriteLine($"  {x.CompanyName} -> OrderID: {x.Order.OrderID}, Total: {x.Order.Total}");
            }
            #endregion

            #region 2. All but the first 2 orders from customers in Washington
            {
                var ordersWA = from c in customers
                               where IsWashington(c)
                               from o in (c.Orders ?? Enumerable.Empty<Order>())
                               select new { c.CompanyName, Order = o };

                var skip2 = ordersWA.Skip(2);
                Console.WriteLine("[Part-2] All but first 2 orders (Washington customers):");
                foreach (var x in skip2)
                    Console.WriteLine($"  {x.CompanyName} -> OrderID: {x.Order.OrderID}, Total: {x.Order.Total}");
            }
            #endregion

            #region 3. Take elements from start until number < its index
            {
                var res = numbers.TakeWhile((n, i) => n >= i);
                Console.WriteLine("[Part-3] TakeWhile(n >= index):");
                Console.WriteLine($"  {string.Join(", ", res)}");
            }
            #endregion

            #region 4. Elements starting from the first divisible by 3
            {
                var res = numbers.SkipWhile(n => n % 3 != 0);
                Console.WriteLine("[Part-4] SkipWhile until first divisible by 3:");
                Console.WriteLine($"  {string.Join(", ", res)}".Replace("string.join", "string.Join")); // safety for older editors
            }
            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region 1. Any dictionary word contains "ei"
            {
                bool hasEi = words.Any(w => w.Contains("ei", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"[Quan-1] Any word contains \"ei\"? {hasEi}");
            }
            #endregion

            #region 2. Grouped list of products only for categories having at least one out-of-stock product
            {
                var q = from p in products
                        group p by p.Category into g
                        where g.Any(p => p.UnitsInStock == 0)
                        select g;

                Console.WriteLine("[Quan-2] Categories with at least one out-of-stock product:");
                foreach (var g in q)
                {
                    Console.WriteLine($"  {g.Key}:");
                    foreach (var p in g) Console.WriteLine($"    {p.ProductName} (UnitsInStock: {p.UnitsInStock})");
                }
            }
            #endregion

            #region 3. Grouped list of products only for categories having all products in stock
            {
                var q = from p in products
                        group p by p.Category into g
                        where g.All(p => p.UnitsInStock > 0)
                        select g;

                Console.WriteLine("[Quan-3] Categories with all products in stock:");
                foreach (var g in q)
                {
                    Console.WriteLine($"  {g.Key}:");
                    foreach (var p in g) Console.WriteLine($"    {p.ProductName} (UnitsInStock: {p.UnitsInStock})");
                }
            }
            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region 1. Group numbers by remainder when divided by 5
            {
                List<int> nums = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
                var groups = from n in nums
                             group n by (n % 5) into g
                             orderby g.Key
                             select g;

                Console.WriteLine("[Grp-1] Numbers grouped by n % 5:");
                foreach (var g in groups)
                    Console.WriteLine($"  Remainder {g.Key}: {string.Join(", ", g)}");
            }
            #endregion

            #region 2. Group words by first letter (dictionary)
            {
                var groups = from w in words
                             where !string.IsNullOrWhiteSpace(w)
                             group w by char.ToUpperInvariant(w[0]) into g
                             orderby g.Key
                             select g;

                Console.WriteLine("[Grp-2] Words grouped by first letter:");
                foreach (var g in groups.Take(10)) // limit output
                    Console.WriteLine($"  {g.Key}: {string.Join(", ", g.Take(10))} ...");
            }
            #endregion

            #region 3. Group by anagram key (same characters together)
            {
                string[] arrWords = { "from", "salt", "earn", "last", "near", "form" };

                var groups = arrWords
                    .GroupBy(w => new string(w.OrderBy(c => c).ToArray()))
                    .OrderBy(g => g.Key);

                Console.WriteLine("[Grp-3] Anagram groups:");
                foreach (var g in groups)
                    Console.WriteLine($"  Key={g.Key}: {string.Join(", ", g)}");
            }
            #endregion

            #endregion
        }

        #region Helpers
        static string[] LoadWords(string path)
        {
            try
            {
                if (!File.Exists(path)) return Array.Empty<string>();
                return File.ReadAllLines(path)
                           .Where(w => !string.IsNullOrWhiteSpace(w))
                           .Select(w => w.Trim())
                           .ToArray();
            }
            catch
            {
                return Array.Empty<string>();
            }
        }

        static bool IsWashington(Customer c)
        {
            // 101 LINQ samples commonly use Region == "WA".
            // Fallback to City == "Washington" if Region is missing.
            if (c == null) return false;
            if (!string.IsNullOrWhiteSpace(c.Region))
                return string.Equals(c.Region, "WA", StringComparison.OrdinalIgnoreCase);

            return !string.IsNullOrWhiteSpace(c.City)
                && string.Equals(c.City, "Washington", StringComparison.OrdinalIgnoreCase);
        }
        #endregion
    }

}
