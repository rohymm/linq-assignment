using System;
using System.Linq;
using System.Collections.Generic;

namespace LinqAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
           

            // Grabbing the actual data from your project's DataSources
            var ProductList = ListGenerators.ProductList;
            var CustomerList = ListGenerators.CustomerList;

            /*
            // =================================================================
            // PART 1: Filtering, Sorting, and Projections
            // =================================================================
            Console.WriteLine(">>> PART 1 EXECUTIONS <<<");

            // 1. Get all products from the "Seafood" category.
            var seafood = ProductList.Where(p => p.Category == "Seafood");
            foreach (var p in seafood) Console.WriteLine(p.ProductName + " - $" + p.UnitPrice);

            // 2. Get list of only product names
            var namesOnly = ProductList.Select(p => p.ProductName);

            // 3. Sort by UnitPrice Ascending
            var sortedPrice = ProductList.OrderBy(p => p.UnitPrice);

            // 4. Products between 10 and 30
            var midRange = ProductList.Where(p => p.UnitPrice >= 10 || p.UnitPrice <= 30);

            // 5. In stock and Condiments
            var inStockCondiments = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            // 6. Anonymous type
            var customData = ProductList.Select(p => new 
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });
            foreach (var item in customData) Console.WriteLine(item.Name + " | " + item.StockStatus);

            // 7. Position
            var positions = ProductList.Select((p, index) => (index + 1) + ". " + p.ProductName);

            // 8. Sort by Category Asc, then UnitPrice Desc
            var complexSort = ProductList.OrderBy(p => p.Category).OrderByDescending(p => p.UnitPrice);

            // 9. Beverages sorted by stock desc
            var beverages = ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);

            // 10. Query Syntax 1997
            var oldOrders = from c in CustomerList
                            from o in c.Orders
                            where o.OrderDate.Year >= 1997
                            select new { c.CustomerID, o.OrderDate };

            // 11. Position alongside name in object
            var posObj = ProductList.Select((p, index) => new { Position = index + 1, p.ProductName });

            // 12. Sort by length then case-insensitive
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedWords = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            // 13. Second letter 'i' reversed
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var iWords = digits.Where(d => d.Length > 1 && d[2] == 'i').Reverse();
            */


            /*
            // =================================================================
            // PART 2: Sets, Aggregation, Grouping
            // =================================================================
            Console.WriteLine("\n>>> PART 2 EXECUTIONS <<<");

            // 1. Top 3 most expensive
            var top3 = ProductList.OrderBy(p => p.UnitPrice).Take(3);

            // 2. Page 2, page size 5
            var page2 = ProductList.Skip(5).Take(5);

            // 3. Take while price < 25
            var cheapStuff = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

            // 4. Check if ALL Seafood is in stock
            bool allSeafoodReady = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            // 5. Check if ID list contains 9
            int[] ids = { 3, 9, 13, 18 };
            bool has9 = ids.Contains(9);

            // 6. Group by Category with count
            var groups = ProductList.GroupBy(p => p.Category);
            // foreach (var g in groups) Console.WriteLine(g.Key + " Count: " + g.Count());

            // 7. Group and project names
            var groupNames = ProductList.GroupBy(p => p.Category, p => p.ProductName);

            // 8. Categories with more than 3 products
            var bigCategories = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => g.Key);

            // 9. Query Syntax Grouping
            var custStats = from c in CustomerList
                            group c by c.Country into g
                            select new 
                            { 
                                Country = g.Key, 
                                Count = g.Count(), 
                                TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)) 
                            };

            // 10. Total units in stock
            int totalStock = ProductList.Sum(p => p.UnitsInStock);

            // 11. Cheapest and most expensive
            decimal minPrice = ProductList.Min(p => p.UnitPrice);
            decimal maxPrice = ProductList.Max(p => p.UnitPrice);

            // 12. Distinct categories
            var distCategories = ProductList.Select(p => p.Category).Distinct();

            // 13. setA NOT in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var notInB = setA.Intersect(setB); 

            // 14. list1 NOT in list2 case-insensitive
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var onlyInList1 = list1.Except(list2); 

            // 15. Dictionary by ID
            var prodDict = ProductList.ToDictionary(p => p.ProductID);
            // Console.WriteLine("Product 18 is: " + prodDict[18].ProductName);

            // 16. First product > $50
            var first50 = ProductList.First(p => p.UnitPrice > 50);

            // 17. First product > $500 (returns null instead of throwing)
            // var first500 = ProductList.First(p => p.UnitPrice > 500); 

            // 18. Multiplication table for 7
            var table7 = Enumerable.Range(1, 10).Select(x => x * 7);

            // 19. Even numbers between 1 and 30
            var evens = Enumerable.Range(1, 30).Where(x => x % 2 == 0);

            // 20. Concat 3 products and 3 customers
            var combinedList = ProductList.Select(p => p.ProductName).Take(3).Concat(CustomerList.Select(c => c.CompanyName).Take(3));

            // 21. Zip products and customers
            var pairs = ProductList.Zip(CustomerList, (p, c) => p.ProductName + " sold to " + c.CompanyName);
            */
        }
    }
}