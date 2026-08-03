using AppProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProject.Service
{
    public class ProductService
    {
        static int nextId = 3;
        static List<Product> Products {  get; set; }
        public static List<Product> GetAll() => Products;
        public static Product Get(int id) => Products.FirstOrDefault(p => p.ProductID == id);

        public static void Add(Product product)
        {
            product.ProductID = nextId++;
            Products.Add(product);
        }
    }
}