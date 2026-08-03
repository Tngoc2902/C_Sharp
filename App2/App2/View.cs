using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp
{
    internal class View
    {
        static void Main(string[] args)
        {
            var manager = new PersonManager();
            var view = new PersonView(manager);
            while (true)
            {
                Console.WriteLine("Manager Person App");
                Console.WriteLine("1: Add person");
                Console.WriteLine("2: Display");
                Console.WriteLine("3: Delete");
                Console.WriteLine("4: Search");
                Console.WriteLine("5: Save to Json File");
                Console.WriteLine("6: Out");
                Console.Write("Enter your choice: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        view.AddPerson();
                        break;
                    case "2":
                        view.DisplayPersons();
                        break;
                    case "3":
                        view.DeletePerson();
                        break;
                    case "4":
                        view.SearchPerson();
                        break;
                    case "5":
                        view.SaveToJsons();
                        break;

                    case "6":
                        Console.WriteLine("Out.");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.");
                        break;
                }
            }
        }
        
    }
}
