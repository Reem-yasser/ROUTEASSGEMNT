using ASSGIMENT01;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ASSIGMENT02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var products = ListGenerator.ProductList;
            //var customers = ListGenerator.CustomerList;
            //Console.WriteLine("Total Products: " + products.Count);
            //Console.WriteLine("Total Customers: " + customers.Count);
            //var words = File.ReadAllLines("dictionary_english.txt");
            //int totalChars = words.Sum(w => w.Length);
            //Console.WriteLine(totalChars);

            #region Element Operators
            //IN LINQ 01 ASSGIMENT
            #endregion

            #region Aggregate Operators
            //IN LINQ 01 ASSGIMENT
            #endregion

            #region Set Operators

            #region 1.Find the unique Category names from Product List
            //var uniqueCategories = ListGenerator.ProductList.Select(p => p.Category).Distinct();
            //foreach (var c in uniqueCategories)
            //    Console.WriteLine(c);
            #endregion

            #region 2.Produce a Sequence containing the unique first letter from both product and customer names.
            //var productLetters = ListGenerator.ProductList.Select(p => p.ProductName[0]);
            //var customerLetters = ListGenerator.CustomerList.Select(c => c.CustomerName[0]);
            //var uniqueLetters = productLetters.Union(customerLetters);

            //foreach (var l in uniqueLetters)
            //    Console.WriteLine(l);
            #endregion

            #region 3.Create one sequence that contains the common first letter from both product and customer names.
            //var productLetters = ListGenerator.ProductList.Select(p => p.ProductName[0]);
            //var customerLetters = ListGenerator.CustomerList.Select(c => c.CustomerName[0]);
            //var commonLetters = productLetters.Intersect(customerLetters);
            //foreach (var l in commonLetters)
            //    Console.WriteLine(l);
            #endregion

            #region 4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            //var productLetters = ListGenerator.ProductList.Select(p => p.ProductName[0]);
            //var customerLetters = ListGenerator.CustomerList.Select(c => c.CustomerName[0]);
            //var difference = productLetters.Except(customerLetters);

            //Console.WriteLine("Product First Letters NOT in Customer Names:");
            //foreach (var l in difference)
            //    Console.WriteLine(l);

            #endregion

            #region 5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            //var last3Chars = ListGenerator.ProductList.Select(p =>p.ProductName.Length >= 3 ? p.ProductName[^3..] : p.ProductName)
            //                               .Concat(ListGenerator.CustomerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName[^3..] : c.CustomerName));

            //Console.WriteLine("Last 3 Characters of All Product & Customer Names:");
            //foreach (var str in last3Chars)
            //    Console.WriteLine(str);
            #endregion

            #endregion

            #region Quantifiers

            #region 1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            //var words = File.ReadAllLines("dictionary_english.txt");
            //var hasei = words.Any(w => w.Contains("ei"));
            //Console.WriteLine($"Any word contains 'ei'? {hasei}");

            #endregion

            #region 2.Return a grouped a list of products only for categories that have at least one product that is out of stock.

            //var categoriesWithOutOfStock = ListGenerator.ProductList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0));

            //Console.WriteLine("Categories that have at least ONE product out of stock:");
            //foreach (var g in categoriesWithOutOfStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //        Console.WriteLine($"   {p.ProductName} - UnitsInStock: {p.UnitsInStock}");
            //}
            #endregion

            #region 3.Return a grouped a list of products only for categories that have all of their products in stock.
            //var allInStock = ListGenerator.ProductList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0));

            //Console.WriteLine("Categories that have ALL products in stock:");
            //foreach (var g in allInStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //        Console.WriteLine($"   {p.ProductName} - UnitsInStock: {p.UnitsInStock}");
            //}
            #endregion

            #endregion

            #region Grouping Operators

            #region 1.Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new(){ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var remainderGroups = numbers.GroupBy(n => n % 5);
            //foreach (var g in remainderGroups)
            //{
            //    Console.WriteLine($"Numbers with a remainder of {g.Key} when divided by 5:");
            //    foreach (var n in g)
            //    {
            //        Console.WriteLine(n);
            //    }
            //    Console.WriteLine(); // line break between groups
            //}
            #endregion

            #region 2.Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input
            //var words = File.ReadAllLines("dictionary_english.txt");
            //var groupedWords = words.GroupBy(w => w[0]);

            //foreach (var g in groupedWords)
            //{
            //    Console.WriteLine($"Letter {g.Key}: {string.Join(", ", g.Take(5))}...");
            //}

            #endregion

            #region 3.Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

            //var x = Arr.GroupBy(word => new string(word.Trim().OrderBy(c => c).ToArray()));

            //foreach (var g in x)
            //{
            //    foreach (var word in g)
            //    {
            //        Console.WriteLine(word);
            //    }
            //    Console.WriteLine("....");
            //}

            #endregion

            #endregion
        }
    }
}
