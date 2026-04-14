
#region Data
using Route_Linq002;

var ProductList = new List<Product>
{
    new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
    new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
    new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
    new Product { ProductID = 4, ProductName = "Chef Anton", Category = "Condiments", UnitPrice = 22, UnitsInStock = 0 },
    new Product { ProductID = 5, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 31 },
    new Product { ProductID = 6, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 0 },
    new Product { ProductID = 7, ProductName = "Tofu", Category = "Produce", UnitPrice = 23, UnitsInStock = 35 },
    new Product { ProductID = 8, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17, UnitsInStock = 29 },
    new Product { ProductID = 9, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62, UnitsInStock = 42 },
    new Product { ProductID = 18, ProductName = "Chocolate", Category = "Confections", UnitPrice = 81, UnitsInStock = 40 }
};

var customers = new List<Customer>
{
    new Customer { CompanyName = "A", Country = "Germany", Orders = new(){ new Order{Total=100}, new Order{Total=200}}},
    new Customer { CompanyName = "B", Country = "France", Orders = new(){ new Order{Total=50}}},
    new Customer { CompanyName = "C", Country = "Germany", Orders = new(){ new Order{Total=70}}}
};

#endregion


#region 1. Top 3 expensive
var top3 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
#endregion

#region 2. Page 2 (size 5)
var page2 = ProductList.Skip(5).Take(5);
#endregion

#region 3. TakeWhile < 25 (ordered)
var takeWhile = ProductList.OrderBy(p => p.UnitPrice)
                          .TakeWhile(p => p.UnitPrice < 25);
#endregion

#region 4. All seafood in stock
var allSeafoodInStock = ProductList
    .Where(p => p.Category == "Seafood")
    .All(p => p.UnitsInStock > 0);
#endregion

#region 5. Contains 9
int[] ids = { 3, 9, 13, 18 };
var contains9 = ids.Contains(9);
#endregion

#region 6. Group + count
var grouped = ProductList.GroupBy(p => p.Category)
    .Select(g => new { Category = g.Key, Count = g.Count() });
#endregion

#region 7. Group + names
var groupNames = ProductList.GroupBy(p => p.Category)
    .Select(g => new { Category = g.Key, Names = g.Select(x => x.ProductName) });
#endregion

#region 8. Categories > 3 products
var categories = ProductList.GroupBy(p => p.Category)
    .Where(g => g.Count() > 3)
    .Select(g => g.Key);
#endregion

#region 9. Query syntax group customers
var query = from c in customers
            group c by c.Country into g
            select new
            {
                Country = g.Key,
                Count = g.Count(),
                TotalOrderValue = g.SelectMany(x => x.Orders).Sum(o => o.Total)
            };
#endregion

#region 10. Total stock
var totalStock = ProductList.Sum(p => p.UnitsInStock);
#endregion

#region 11. Min & Max price
var minPrice = ProductList.Min(p => p.UnitPrice);
var maxPrice = ProductList.Max(p => p.UnitPrice);
#endregion

#region 12. Distinct categories
var distinctCategories = ProductList.Select(p => p.Category).Distinct();
#endregion

#region 13. setA NOT in setB
int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };
var diff = setA.Except(setB);
#endregion

#region 14. Case-insensitive diff
string[] list1 = { "Germany", "France", "UK", "Spain" };
string[] list2 = { "france", "SPAIN", "Italy" };

var result14 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
#endregion

#region 15. Dictionary + get ID 18
var dict = ProductList.ToDictionary(p => p.ProductID);
var product18 = dict[18];
#endregion

#region 16. First price > 50
var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
#endregion

#region 17. FirstOrDefault > 500
var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
#endregion

#region 18. Multiplication table of 7
var table7 = Enumerable.Range(1, 10)
    .Select(x => $"7 x {x} = {7 * x}");
#endregion

#region 19. Even numbers 1–30
var evens = Enumerable.Range(1, 30).Where(x => x % 2 == 0);
#endregion

#region 20. Concat first 3 names
var names1 = ProductList.Take(3).Select(p => p.ProductName);
var names2 = customers.Take(3).Select(c => c.CompanyName);
var concat = names1.Concat(names2);
#endregion

#region 21. Zip product + customer
var zipped = ProductList.Zip(customers,
    (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
#endregion