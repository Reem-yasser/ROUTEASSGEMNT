using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ASSGIMENT01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerator.ProductList;
            var customers = ListGenerator.CustomerList;

            //Console.WriteLine("Total Products: " + products.Count);
            //Console.WriteLine("Total Customers: " + customers.Count);

            #region ELEMENT OPERATORS

            #region 1.Get first Product out of Stock
            //var firstOutOfStock = ListGenerator.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(firstOutOfStock);
            #endregion

            #region 2.Return the first product whose Price > 1000 unless there is no match, in which case null is returned.
            //var firstproduct = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(firstproduct != null ? firstproduct.ToString: "Not Found");
            #endregion

            #region 3.Retrieve the second number greater than 5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int secondNumber = Arr.Where(n => n > 5).Skip(1).First();
            //Console.WriteLine(secondNumber);
            #endregion


            #endregion


            #region AGGREGATE OPERATORS

            #region 1.Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var theoddnumcount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(theoddnumcount);
            #endregion

            #region 2.Return a list of customers and how many orders each has
            //var customerordercount = from c in ListGenerator.CustomerList
            //                         select new
            //                         {
            //                             c.CustomerName,
            //                             ordercount = c.Orders.Count(),
            //                         };
            //foreach (var item in customerordercount)
            //    Console.WriteLine($"{item.CustomerName} : {item.ordercount} orders");
            #endregion

            #region 3.Return a list of categories and how many products each has
            //var productpercategories = from p in ListGenerator.ProductList
            //                           group p by p.Category into cat
            //                           select new
            //                           {
            //                               Category = cat.Key,
            //                               productcount = cat.Count()

            //                           };
            //foreach (var c in productpercategories)
            //    Console.WriteLine($"{c.Category}: {c.productcount}");
            #endregion

            #region 4.Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int sum = Arr.Sum();
            //Console.WriteLine(sum);
            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //int totalChars = words.Sum(w => w.Length);
            //Console.WriteLine(totalChars);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //int minLength = words.Min(w => w.Length);
            //Console.WriteLine(minLength);

            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //int maxLength = words.Max(w => w.Length);
            //Console.WriteLine(maxLength);
            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //double avgLength = words.Average(w => w.Length);
            //Console.WriteLine(avgLength);
            #endregion

            #region 9. Get the total units in stock for each product category.
            //var totalUnitsByCategory =from p in ListGenerator.ProductList
            //                          group p by p.Category into cat
            //                          select new
            //                          {
            //                              Category = cat.Key,
            //                              TotalUnits = cat.Sum(p => p.UnitsInStock)
            //                          };

            //foreach (var item in totalUnitsByCategory)
            //    Console.WriteLine($"{item.Category}: {item.TotalUnits}");

            #endregion

            #region 10. Get the cheapest price among each category's products
            //var cheapestByCategory = from p in ListGenerator.ProductList
            //                         group p by p.Category into cat
            //                         select new
            //                         {
            //                             Category = cat.Key,
            //                             CheapestPrice = cat.Min(p => p.UnitPrice)
            //                         };

            //foreach (var item in cheapestByCategory)
            //    Console.WriteLine($"{item.Category}: {item.CheapestPrice}");
            #endregion

            #region 11. Get the products with the cheapest price in each category (Use Let)
            //var cheapestProducts = from p in ListGenerator.ProductList
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(p => p.UnitPrice)
            //                       select new
            //                       {
            //                           Category = g.Key,
            //                           Products = g.Where(p => p.UnitPrice == minPrice)
            //                       };

            //foreach (var cat in cheapestProducts)
            //{
            //    Console.WriteLine($"Category: {cat.Category}");
            //    foreach (var product in cat.Products)
            //        Console.WriteLine($" - {product.ProductName} ({product.UnitPrice})");
            //}

            #endregion

            #region 12. Get the most expensive price among each category's products.
            //var mostExpensivePrice = from p in ListGenerator.ProductList
            //                         group p by p.Category into g
            //                         select new
            //                         {
            //                             Category = g.Key,
            //                             maxprice= g.Max(p => p.UnitPrice)
            //                         };

            //foreach (var item in mostExpensivePrice)
            //    Console.WriteLine($"{item.Category}: {item.maxprice}");
            #endregion

            #region 13. Get the products with the most expensive price in each category.
            //var mostExpensiveProducts = from p in ListGenerator.ProductList
            //                            group p by p.Category into g
            //                            let maxPrice = g.Max(p => p.UnitPrice)
            //                            select new
            //                            {
            //                                Category = g.Key,
            //                                Products = g.Where(p => p.UnitPrice == maxPrice)
            //                            };

            //foreach (var cat in mostExpensiveProducts)
            //{
            //    Console.WriteLine($"Category: {cat.Category}");
            //    foreach (var product in cat.Products)
            //        Console.WriteLine($" - {product.ProductName} ({product.UnitPrice})");
            //}

            #endregion

            #region 14. Get the average price of each category's products.
            //var averagePrice = from p in ListGenerator.ProductList
            //                   group p by p.Category into g
            //                   select new
            //                   {
            //                       Category = g.Key,
            //                       AvgPrice = g.Average(p => p.UnitPrice)
            //                   };

            //foreach (var cat in averagePrice)
            //    Console.WriteLine($"{cat.Category}: {cat.AvgPrice:F2}");
            #endregion

            #endregion


            #region ORDERING OPERATORS

            #region 1. Sort a list of products by name
            //var sortedByName = ListGenerator.ProductList.OrderBy(p => p.ProductName);

            //foreach (var p in sortedByName)
            //    Console.WriteLine(p.ProductName);
            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in sortedWords)
            //    Console.WriteLine(w);

            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var sortedByStock = ListGenerator.ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in sortedByStock)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = Arr.OrderBy(w => w.Length).ThenBy(w => w);

            //foreach (var w in sortedDigits)
            //    Console.WriteLine(w);

            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortwords=Arr.OrderBy(w=>w.Length).ThenBy(w=>w , StringComparer.OrdinalIgnoreCase);
            //foreach (var w in sortwords)
            //    Console.WriteLine(w);
            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var sortproduct = ListGenerator.ProductList .OrderBy(p=>p.Category).ThenByDescending(p=>p.UnitPrice);
            //foreach (var p in sortproduct)
            //    Console.WriteLine($"{p.Category} - {p.ProductName} ({p.UnitPrice})");
            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var w in sortedWords)
            //    Console.WriteLine(w);
            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(w => w.Length > 1 && w[1] == 'i').Reverse();
            //foreach (var w in result)
            //    Console.WriteLine(w);

            #endregion

            #endregion


            #region TRANSFORMATION OPERATORS

            #region 1. Return a sequence of just the names of a list of products.
            //var productname = ListGenerator.ProductList.Select(p =>p.ProductName);

            //foreach (var item in productname)
            //    Console.WriteLine(item);

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var wordseq = words.Select(w => new { upper=w.ToUpper() ,lower=w.ToLower() });
            //foreach (var w in wordseq)
            //    Console.WriteLine($"Upper: {w.upper}, Lower: {w.lower}");
            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type
            //var productInfo = ListGenerator.ProductList
            //                 .Select(p => new
            //                 {
            //                     p.ProductName,
            //                     p.Category,
            //                     Price = p.UnitPrice
            //                 });

            //foreach (var item in productInfo)
            //    Console.WriteLine($"{item.ProductName} : {item.Category} : {item.Price}");
            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matches = Arr.Select((num, index) => new { Number = num, Index = index })
            //                  .Where(x => x.Number == x.Index);
            //foreach (var m in matches)
            //    Console.WriteLine($"Number {m.Number} is in the correct position {m.Index}");
            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { A = a, B = b };

            //foreach (var pair in pairs)
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            #endregion

            #region 6. Select all orders where the order total is less than 500.00.
            //var cheapOrders = from c in ListGenerator.CustomerList
            //                  from o in c.Orders
            //                  where o.Total < 500
            //                  select new
            //                  {
            //                      c.CustomerName,
            //                      o.OrderID,
            //                      o.Total
            //                  };

            //foreach (var order in cheapOrders)
            //    Console.WriteLine($"{order.CustomerName} - Order {order.OrderID}: {order.Total}");
            #endregion

            #region 7. Select all orders where the order was made in 1998 or later.
            //var recentOrders = from c in ListGenerator.CustomerList
            //                   from o in c.Orders
            //                   where o.OrderDate.Year >= 1998
            //                   select new
            //                   {
            //                       c.CustomerName,
            //                       o.OrderID,
            //                       o.OrderDate
            //                   };

            //foreach (var order in recentOrders)
            //    Console.WriteLine($"{order.CustomerName} - Order {order.OrderID} ({order.OrderDate:d})");
            #endregion
            #endregion




        }
    }
}
