using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp
{
    public class View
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
                Console.WriteLine("4: Edit");
                Console.WriteLine("5: Search");
                Console.WriteLine("6: Save to Json File");
                Console.WriteLine("7: Out");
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
                        view.EditPerson();
                        break;
                    case "5":
                        view.SearchPerson();
                        break;
                    case "6":
                        view.SaveToJsons();
                        break;
                    case "7":
                        Console.WriteLine("Out.");
                        return;
                    default:
                        Console.WriteLine("Invaild selection. Please enter again");
                        Console.WriteLine("Press any key to continue...");
                        Console.WriteLine(".............");
                        break;
                }
            }
        }
        
    }
}
