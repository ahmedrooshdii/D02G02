using D02;
using System.Net.Http.Headers;
using static D02.ListGenerators;

namespace D02G02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(ProductList[0]);
            //Console.WriteLine(CustomerList[0]);

            #region Where - filteration
            // fluent syntax
            //var result = ProductList.Where(p => p.UnitsInStock == 0);

            // query expression
            //result = from p in ProductList
            //where p.UnitsInStock == 0
            //select p;

            //var result = ProductList.Where((p, i) => (p.UnitsInStock == 0) && (i <= 5));
            //valid only in fluent syntax
            //can't be written using query expression
            #endregion

            #region Select - Transformation / Projection
            // same data type
            //var result = ProductList.Select(p => new Product()
            //{
            //    ProductID = p.ProductID,
            //    UnitsInStock = p.UnitsInStock,
            //    Category = p.Category,
            //    ProductName = p.ProductName,
            //    UnitPrice = 0.9M * p.UnitPrice
            //}).Where(p => p.UnitPrice > 100);

            //var dicountedList = ProductList.Select(p => new Product()
            //{
            //    ProductID = p.ProductID,
            //    UnitsInStock = p.UnitsInStock,
            //    Category = p.Category,
            //    ProductName = p.ProductName,
            //    UnitPrice = 0.9M * p.UnitPrice
            //});

            //var filteredList = dicountedList.Where(p => p.UnitPrice > 100);

            //result = from p in ProductList
            //         select new Product()
            //         {
            //             ProductID = p.ProductID,
            //             UnitsInStock = p.UnitsInStock,
            //             Category = p.Category,
            //             ProductName = p.ProductName,
            //             UnitPrice = 0.9M * p.UnitPrice
            //         }
            //         into taxedPrd // restart the query : into (from taxedPrd in dicountedList)
            //         where taxedPrd.UnitPrice > 100
            //         select taxedPrd;
            // another data type
            //var result = ProductList.Select(p => p.ProductName);

            // Indexed Select
            //var result = ProductList.Select((p, i) => new { Index = i, p.ProductName });
            #endregion

            #region Ordering
            //var result = ProductList
            //    .OrderBy(p => p.UnitsInStock)
            //    .ThenBy(p => p.UnitPrice);

            //result = from p in ProductList
            //         orderby p.UnitsInStock, p.UnitPrice descending
            //         select p;

            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);

            //result = from p in ProductList
            //         orderby p.UnitsInStock descending
            //         select p;
            #endregion

            #region Element operators - immidiate execution
            /// valid only in fluent syntax
            //ProductList.Clear();
            //var result = ProductList.First();
            //result = ProductList.Last();

            //var result = ProductList.FirstOrDefault();
            // result = defualt (Product)
            //result = ProductList.LastOrDefault();

            //var result = ProductList.First(p => p.UnitsInStock == 0);
            //result = ProductList.Last(p => p.UnitsInStock == 0);

            //var result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //result = ProductList.LastOrDefault(p => p.UnitsInStock == 0);


            //var result = ProductList.ElementAtOrDefault(17);

            //List<Product> list = new List<Product>();
            //list.Add(ProductList[8]);
            //var result = list.Single(); // 0 2+

            //var result = ProductList.Single(p => p.UnitsInStock == 0);
            //var result = ProductList.SingleOrDefault(p => p.UnitsInStock == 0);
            #endregion

            #region Hybrid syntax (Quer expression).Fluent syntax
            //var result = (from p in ProductList
            //              where p.UnitsInStock == 0
            //              select p).FirstOrDefault();
            #endregion

            #region Aggregate
            //var result = ProductList.Count();
            //var result = ProductList.Max();
            //var result = ProductList.Max(p => p.UnitPrice);
            //var result = ProductList.Min(p => p.ProductName.Length);

            //var result = (from p in ProductList
            //             where p.ProductName.Length == ProductList.Min(p => p.ProductName.Length)
            //             select p).FirstOrDefault();

            //var result = ProductList.Average(p => p.UnitPrice);
            //result = ProductList.Sum(p => p.UnitsInStock);
            // Aggregate ??
            #endregion

            #region SelectMany
            //List<string> names = new List<string>() { "Ahmed Roshdi", "Ali Salah", "Manar Mohammed", "Nouran Kotb"};
            // Output sequence >= input sequence :: element → sequence

            //var result = names.SelectMany(fn => fn.Split(" "));
            //var result = names.Select(fn => fn);

            // query expression
            // Use multiple from to produce select many operatot

            //result = from fn in names
            //         from sn in fn.Split(" ")
            //         select sn;
            #endregion

            #region Generators
            // only way to call this is using static 
            //var result = Enumerable.Range(0,100); // 0 .. 99
            //var result = Enumerable.Empty<string>(); // new List<string>();
            //var result = Enumerable.Repeat(3, 10);
            //var result = Enumerable.Repeat(ProductList[0], 10);

            //ProductList[0].UnitsInStock = 10;
            #endregion

            #region Casting operators
            //List<Product> result = ProductList.Where(p => p.UnitsInStock == 0).ToList();
            //Product[] arr = ProductList.Where(p => p.UnitsInStock == 0).ToArray();
            #endregion

            #region Set operator
            List<int> seq01 = Enumerable.Range(0, 100).ToList();   // 0 .. 99
            List<int> seq02 = Enumerable.Range(50, 100).ToList();  // 50.. 149

            var result = seq01.Union(seq02);
            result = seq01.Concat(seq02);
            var result02 = result.Distinct();

            result = seq01.Except(seq02);
            result = seq01.Intersect(seq02);
            #endregion
            //var service = new OrderService();
            //var orders = service.GetCustomerOrders(-1);


            //foreach (var order in orders)
            //    Console.WriteLine(order);

            foreach (var r in result)
                Console.Write($"{r}, ");

            //Console.WriteLine(result);
            //Console.WriteLine(result?.ProductName ?? "NA");
        }
    }
}
