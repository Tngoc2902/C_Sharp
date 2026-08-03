using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Index
    {
        static void Main(string[] args)
        {
            Controller contro = new Controller();
            Person? persons = null;
            while (true)
            {
                Console.WriteLine("----Manager App----");
                Console.WriteLine("1. Add customer");
                Console.WriteLine("2. Display list customer");
                Console.WriteLine("3. Delete customer");
                Console.WriteLine("4. Search customer");
                Console.WriteLine("5. Edit customer");
                Console.WriteLine("6. Exit");
                Console.Write("Enter the your choice: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        contro.AddCustomer(persons);
                        break;
                    case "2":
                        contro.DisplayCustomer();
                        break;
                    case "3":
                        contro.RemoveCustomer(persons);
                        break;
                    case "4":
                        contro.Search();
                        break;
                    case "5":
                        contro.EditCustomer(persons);
                        break;
                    case "6":
                        Console.Write("Exit");
                        return;
                    default:
                        Console.WriteLine("Enter the number Invalid");
                        break;
                }
            }
        }
    }
}
