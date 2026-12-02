using LINQ.DataSources;
using LINQ.Models;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = Source.ProductList;
            var customers = Source.CustomerList;

            // 1. Top 3 most expensive products
            Console.WriteLine("1. Top 3 most expensive products");
            foreach (var p in products.OrderByDescending(p => p.UnitPrice).Take(3))
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:F2}");

            // 2. Page 2 of products, page size = 5
            Console.WriteLine("\n2. Page 2 (page size 5)");
            int pageSize = 5, page = 2;
            foreach (var p in products.Skip((page - 1) * pageSize).Take(pageSize))
                Console.WriteLine($"{p.ProductID}. {p.ProductName}");

            // 3. Take while UnitPrice < 25 (ordered by price)
            Console.WriteLine("\n3. Products while UnitPrice < 25 (ordered by price)");
            foreach (var p in products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25))
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:F2}");

            // 4. Are all Seafood products in stock?
            Console.WriteLine("\n4. All Seafood products in stock?");
            bool allSeafoodInStock = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine(allSeafoodInStock);

            // 5. Does the ID list contain 9?
            Console.WriteLine("\n5. Does the ID list contain 9?");
            int[] ids = { 3, 9, 13, 18 };
            Console.WriteLine(ids.Contains(9));

            // 6. Group by Category with product count
            Console.WriteLine("\n6. Products per category");
            foreach (var g in products.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key}: {g.Count()} products");

            // 7. Group by Category, project only product names
            Console.WriteLine("\n7. Product names per category");
            var namesByCategory = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Names = g.Select(p => p.ProductName) });
            foreach (var g in namesByCategory)
            {
                Console.WriteLine(g.Category);
                foreach (var name in g.Names)
                    Console.WriteLine($"   {name}");
            }

            // 8. Categories with more than 3 products
            Console.WriteLine("\n8. Categories with more than 3 products");
            foreach (var g in products.GroupBy(p => p.Category).Where(g => g.Count() > 3))
                Console.WriteLine($"{g.Key} ({g.Count()})");

            // 9. Query syntax: group customers by Country
            Console.WriteLine("\n9. Customers grouped by Country (query syntax)");
            var byCountry = from c in customers
                            group c by c.Country into g
                            select new
                            {
                                Country = g.Key,
                                Count = g.Count(),
                                TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                            };
            foreach (var item in byCountry)
                Console.WriteLine($"{item.Country} | Customers: {item.Count} | TotalOrderValue: {item.TotalOrderValue:F2}");

            // 10. Total units in stock
            Console.WriteLine("\n10. Total units in stock");
            Console.WriteLine(products.Sum(p => p.UnitsInStock));

            // 11. Cheapest and most expensive prices
            Console.WriteLine("\n11. Cheapest and most expensive prices");
            Console.WriteLine($"Cheapest: {products.Min(p => p.UnitPrice):F2}");
            Console.WriteLine($"Most expensive: {products.Max(p => p.UnitPrice):F2}");

            // 12. Distinct categories
            Console.WriteLine("\n12. Distinct categories");
            foreach (var category in products.Select(p => p.Category).Distinct())
                Console.WriteLine(category);

            // 13. IDs in setA but not in setB
            Console.WriteLine("\n13. In setA but not in setB");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            Console.WriteLine(string.Join(", ", setA.Except(setB)));

            // 14. Countries in list1 but not in list2 (case-insensitive)
            Console.WriteLine("\n14. In list1 but not in list2 (case-insensitive)");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            Console.WriteLine(string.Join(", ", list1.Except(list2, StringComparer.OrdinalIgnoreCase)));

            // 15. Dictionary keyed by ProductID, then product with ID = 18
            Console.WriteLine("\n15. Dictionary<int, Product>, product with ID 18");
            Dictionary<int, Product> productById = products.ToDictionary(p => p.ProductID);
            Console.WriteLine(productById[18]);

            // 16. First product with price > 50
            Console.WriteLine("\n16. First product with UnitPrice > 50");
            Console.WriteLine(products.First(p => p.UnitPrice > 50));

            // 17. First product with price > 500 (null instead of an exception)
            Console.WriteLine("\n17. First product with UnitPrice > 500 (FirstOrDefault)");
            var expensive = products.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(expensive == null ? "null" : expensive.ToString());

            // 18. Multiplication table row for 7
            Console.WriteLine("\n18. Multiplication table row for 7");
            foreach (var n in Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}"))
                Console.WriteLine(n);

            // 19. Even numbers between 1 and 30
            Console.WriteLine("\n19. Even numbers between 1 and 30");
            Console.WriteLine(string.Join(", ", Enumerable.Range(1, 30).Where(n => n % 2 == 0)));

            // 20. First 3 product names concatenated with first 3 customer names
            Console.WriteLine("\n20. First 3 product names + first 3 customer names");
            var combined = products.Take(3).Select(p => p.ProductName)
                .Concat(customers.Take(3).Select(c => c.CustomerName));
            foreach (var item in combined)
                Console.WriteLine(item);

            // 21. Pair each product with a customer by position
            Console.WriteLine("\n21. Product sold to customer (Zip)");
            var pairs = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CustomerName}");
            foreach (var pair in pairs)
                Console.WriteLine(pair);
        }
    }
}
