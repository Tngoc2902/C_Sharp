using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class View
    {
        static void Main(string[] args)
        {
            Controller controller = new();
            Products product = null;
            Customer customers = null;
            while (true)
            {
                Console.WriteLine("-----Manager Store-----");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Search by Name");
                Console.WriteLine("4. Edit Product");
                Console.WriteLine("5. Delete Product");
                Console.WriteLine("6. Save to JSON");
                Console.WriteLine("7. Check Out");
                Console.WriteLine("8. Exit");
                Console.WriteLine("-----------------------");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        controller.AddProduct(product);
                        break;
                    case "2":
                        controller.GetAllProducts();
                        break;
                    case "3":
                        controller.SearchName();
                        break;
                    case "4":
                        controller.editProducts(product);
                        break;
                    case "5":
                        controller.DeleteProduct(product);
                        break;
                    case "6":
                        controller.SavetoJson();
                        break;
                    case "7":
                        controller.CheckOutModel(product, customers);
                        break;
                    case "8":
                        Console.WriteLine("Exiting the application!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
            }
        }
    }
}
