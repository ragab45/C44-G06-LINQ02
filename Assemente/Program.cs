namespace Assemente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo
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
                        select new { Name = c.CompanyName, OrdersCount = (c.Orders == null ? 0 : c.Orders.Count) };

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

            #endregion
        }
    }
}
