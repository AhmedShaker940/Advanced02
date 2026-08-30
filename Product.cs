using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02Advanced
{
    internal class Product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        

        public static List<Product> SearchProducts(List<Product> products,Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach(Product product in products)
            {
                if(filter(product)) result.Add(product);
            }
            return result;
        }

        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach(Product product in products)
            {
                action(product);
            }
        }
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result =new List<string>();

            foreach (Product product in products)
                result.Add(transform(product));
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> alert)
        {
            List<Product> result =new List<Product>();
            foreach (Product product in products)
                if(alert(product))
                    result.Add(product);
            return result;
        }
    }
}
