using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Products
    {
        public string NameProduct { get; set; }
        public string DescriptionProduct { get; set; }
        public decimal PriceProduct { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int QuantityProduct { get; set; }
        public Products(string name, string desciption, decimal price, int quantity, DateTime createAt)
        {
            this.NameProduct = name;
            this.DescriptionProduct = desciption;
            this.PriceProduct = price;
            this.QuantityProduct = quantity;
            this.CreatedAt = createAt;
        }

        public override string ToString()
        {
            return $"{NameProduct} - {DescriptionProduct} - {PriceProduct:C} - {QuantityProduct} in stock - {CreatedAt}";
        }
    }
}
