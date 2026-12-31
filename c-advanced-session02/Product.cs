using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session02
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }

        public static void SearchProducts(List<Product> products, Func<Product, bool> Filter)
        {
            Console.WriteLine();
            foreach (Product item in products)
            {
                if (Filter(item))
                {

                    Console.WriteLine($"{item.Name} - ${item.Price} (Stock : {item.Stock})");
                }

            }
            Console.WriteLine();
        }

        public static void PrintReport(List<Product> products, Action<Product> Filter)
        {

            foreach (Product item in products)
            {
                Filter(item);
            }

        }

        public static void TransformProducts(List<Product> products, Func<Product, string> Filter)
        {
            foreach (Product item in products)
            {
                Filter(item);
            }
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> Filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product item in products)
            {
                if (Filter(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
    }
}