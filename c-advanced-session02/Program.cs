using System.Reflection.Emit;
using System.Threading.Channels;

namespace c_advanced_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
          {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
          };

            #region Task 1

            
            //Func<Product, bool> filterElec = product => product.Category == "Electronics";


            //Console.WriteLine("---Electronics---");
            //Product.SearchProducts(catalog, filterElec);


            //Func<Product, bool> filterUnde50 = product => product.Price < 50;
            //Console.WriteLine("---Under $50---");
            //Product.SearchProducts(catalog, filterUnde50);


            //Func<Product, bool> filterInStock = product => product.Stock>0 ;
            //Console.WriteLine("---In stock---");
            //Product.SearchProducts(catalog, filterInStock);


            //Func<Product, bool> filterClothingUnder100 = product => product.Category== "Clothing" &&product.Price<100;
            //Console.WriteLine("---Closthing under $100---");
            //Product.SearchProducts(catalog, filterClothingUnder100);

            #endregion

            #region Task 3

            Console.WriteLine("\n---Short Report---\n");
            Action<Product> FilterShortReport = product => { Console.WriteLine($"{product.Name}-${product.Price}"); };
            Product.PrintReport(catalog, FilterShortReport);

            Console.WriteLine("\n---Detailed Report---\n");
            Action<Product> FilterDetailedReport = product => { Console.WriteLine($"[{product.Category}] {product.Name} |price:${product.Price} | Stock : {product.Stock}"); };
            Product.PrintReport(catalog, FilterDetailedReport);

            Console.WriteLine("\n---Summary List---\n");

            List<string> TextOfProduct=new();

            Func<Product, string> SummaryFilter = product =>
            {
                TextOfProduct.Add($"{product.Name}(${product.Price})");
                return ($"{product.Name}(${product.Price})");

            };
            
            Product.TransformProducts(catalog,SummaryFilter);

            Action print = delegate ()
            {
                foreach (string item in TextOfProduct)
                {
                    Console.WriteLine(item);
                }
            };

            print();

            TextOfProduct = new();
            Console.WriteLine("\n--- Price Labels---\n");
            
            Func<Product, string> PriceLabelsFilter = product =>
            {
                if (product.Price>100)
                {
                    TextOfProduct.Add($"{product.Name} : Expensive!");
                    return (($"{product.Name} : Expensive!"));
                }
                TextOfProduct.Add($"{product.Name} : Affordable");
                return (($"{product.Name} : Affordable"));

            };
            Product.TransformProducts(catalog, PriceLabelsFilter);
            print();

            List<Product> Products = new();
            Predicate<Product> predicate = Product => Product.Stock < 20;
            Products=Product.FilterProducts(catalog, predicate);

            Console.WriteLine("\n---Low-Stock Alert---\n");
            foreach (Product item in Products)
            {
                Console.WriteLine($"[Low-Stock Alert] {item.Name} : only {item.Stock} left!");
            }
            #endregion
        }
    }
}
