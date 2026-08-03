using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ProjectApp
{


    public class PersonView : Exception
    {
        private readonly PersonManager manager;

        public PersonView(PersonManager manager)
        {
            this.manager = manager;
        }

        string fullName, email, phone, address;
        int age;

        // Add person
        public void AddPerson()
        {
            while (true)
            {
                Console.Write("Enter the Name: ");
                fullName = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(fullName))
                    break;
                Console.WriteLine("Error: Name cannot be empty. Please enter again.");
            }

            while (true)
            {
                Console.Write("Enter the Age: ");
                int age = 0;
                if (int.TryParse(Console.ReadLine(), out age) && age >= 0)
                {
                    this.age = age;
                    break;
                }
                Console.WriteLine("Error: Age must be a non-negative integer. Please enter again.");
            }

            while (true)
            {
                Console.Write("Enter the Email: ");
                email = Console.ReadLine() ?? string.Empty;
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, emailPattern))
                    break;
                Console.WriteLine("Error: Invalid email format. Please enter again.");
            }

            while (true)
            {
                Console.Write("Enter the Phone Numbers: ");
                phone = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(phone) && Regex.IsMatch(phone, @"^0\d{9}$"))
                    break;
                Console.WriteLine("Error: Invalid phone number format. Please enter again.");
            }

            while (true)
            {
                Console.Write("Enter your Address: ");
                address = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(phone))
                {
                    break;
                }
                Console.WriteLine("Error: Address cannot be empty. Please enter again.");
            }

            manager.AddPerson(new Person(fullName, age, email, phone, address));

            Console.WriteLine("Add person success.");
            Console.WriteLine("Press any key to continue...");
        }

        // Display all persons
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
                Console.WriteLine("Press any key to continue...");
            }
        }

        // Delete person by name
        public void DeletePerson()
        {
            Console.Write("Enter the name to delete: ");
            var delName = Console.ReadLine() ?? string.Empty;
            if (manager.DeleteByName(delName))
            {
                Console.WriteLine("Deleted.");
                Console.WriteLine("Press any key to continue...");
            }
            else
                Console.WriteLine("Not found.");
        }


        // Edit person
        public void EditPerson()
        {
            Console.Write("Enter the name to edit: ");
            var editName = Console.ReadLine() ?? string.Empty;
            var person = manager.GetAll().FirstOrDefault(p => p.FullName.Equals(editName, StringComparison.OrdinalIgnoreCase));
            if (person == null)
            {
                Console.WriteLine("Not found.");
                return;
            }
            Console.WriteLine("Editing person: " + person.ToString());
            AddPerson();
            person.FullName = fullName;
            person.Age = age;
            person.Email = email;
            person.Phone = phone;
            person.Address = address;
            Console.WriteLine("Edit success");
        }

        // Search person by name
        public void SearchPerson()
        {
            Console.Write("Enter the name to search: ");
            var searchName = Console.ReadLine() ?? string.Empty;
            var found = manager.SearchByName(searchName);
            if (found.Count == 0)
            {
                Console.WriteLine("Not found.");
            }
            else
                foreach (var p in found)
                    Console.WriteLine(p.ToString());
            Console.WriteLine("Press any key to continue...");
        }


        //save to json file
        public void SaveToJsons()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(manager.GetAll(), options);
            if (!Directory.Exists("JsonFiles"))
            {
                Directory.CreateDirectory("JsonFiles");
                Console.WriteLine("JsonFiles directory created.");
            }
            else
            {
                Console.WriteLine("JsonFiles directory already exists.");
            }
            File.WriteAllText("persons.json", json);
            Console.WriteLine(json);
        }
    }
}