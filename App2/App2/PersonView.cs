using System;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ProjectApp
{
    public class PersonView
    {
        private readonly PersonManager manager;

        public PersonView(PersonManager manager)
        {
            this.manager = manager;
        }

        public void AddPerson()
        {
            Console.Write("Enter the Name: ");
            var fullName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the Age: ");
            int age = 0;
            int.TryParse(Console.ReadLine(), out age);

            Console.Write("Enter the Email: ");
            var email = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the Phone Numbers: ");
            var phone = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the Address: ");
            var address = Console.ReadLine() ?? string.Empty;

            manager.AddPerson(new Person(fullName, age, email, phone, address));

            Console.WriteLine("Add person success.");
        }

        public void DisplayPersons()
        {
            var all = manager.GetAll();
            if (all.Count == 0)
            {
                Console.WriteLine("Not found.");
            }
            else
            {
                foreach (var p in all)
                    Console.WriteLine(p.ToString());
            }
        }

        public void DeletePerson()
        {
            Console.Write("Enter the name to delete: ");
            var delName = Console.ReadLine() ?? string.Empty;
            if (manager.DeleteByName(delName))
                Console.WriteLine("Deleted.");
            else
                Console.WriteLine("Not found.");
        }

        public void SearchPerson()
        {
            Console.Write("Enter the name to search: ");
            var searchName = Console.ReadLine() ?? string.Empty;
            var found = manager.SearchByName(searchName);
            if (found.Count == 0)
                Console.WriteLine("Not found.");
            else
                foreach (var p in found)
                    Console.WriteLine(p.ToString());
        }

        public void SaveToJsons()
        {
            var saved = manager.SaveToJsons();
            var options = new JsonSerializerOptions { AllowOutOfOrderMetadataProperties = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
            var json = JsonSerializer.Serialize(saved, options);
        }
    }
}