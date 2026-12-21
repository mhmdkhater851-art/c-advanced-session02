using System.Reflection.Emit;
using System.Threading.Channels;

namespace c_advanced_session02
{
    internal class Program
    {

        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new List<Product>();

            for (int i = 0; i < products.Count; i++)
            {
                if (condition(products[i]))
                {
                    result.Add(products[i]);
                }
               
            }
            return result;
        }

        static void PrintReport(List<Product> products , Action<Product> action)
        {
            for (int i = 0; i < products.Count; i++)
            {
                action(products[i]);

            }
        }

        static List<string> TransformProducts (List<Product> products , Func<Product, string> stringFactory)
        {
            List<string> result = new List<string>();
            for (int i = 0; i < products.Count; i++)
            {
                result.Add(stringFactory(products[i]));
            }
            return result;
        }

        static List<Product> FilterProducts (List<Product> products , Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();
            for (int i = 0; i < products.Count; i++)
            {
                if (predicate(products[i]))
                {
                    result.Add(products[i]);
                }

            }
            return result;

        }
        static void Main(string[] args)
        {
            #region Task01
            List<Product> catalog = new()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10},
                new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80},
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15}

            };
            List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            Console.WriteLine("--- Electronics ---");
            foreach (Product p in electronics)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock : {p.Stock})");
            }
            Console.WriteLine();
            List<Product> cheap = SearchProducts(catalog, p => p.Price < 50);
            Console.WriteLine("--- Under $50 ---");
            foreach (Product p in cheap)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock : {p.Stock})");
            }
            Console.WriteLine();
            List<Product> inStock = SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("--- In Stock ---");
            foreach (Product p in inStock)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock : {p.Stock})");
            }
            Console.WriteLine();
            List<Product> clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            Console.WriteLine("--- Clothing Under 100 ---");
            foreach (Product p in clothingUnder100)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock : {p.Stock})");
            }
            Console.WriteLine();
            #endregion

            #region Task3.1 => Print Reports

            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();
            #endregion

            #region Task3.2 => Transform Products
            List<string> summaryList = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            Console.WriteLine("--- Summary List ---");
            foreach(string s in summaryList)
            {
                Console.WriteLine(s);
            }

            List<string> priceLabels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");
            foreach (string label in priceLabels)
            {
                Console.WriteLine(label);
            }
            Console.WriteLine();
            #endregion

            #region Task3.3 => Filter Products
            
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            Console.WriteLine("--- Low - Stock Alert ---");
            foreach (Product p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }

            #endregion



        }
    }
}
