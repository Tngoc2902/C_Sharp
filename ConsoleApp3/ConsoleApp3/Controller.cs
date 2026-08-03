using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Controller
    {
        private readonly List<Person> _persons = [];
        private string nameCustomer, addressCustomer, emailCustomer, phoneCustomer;
        public void AddCustomer(Person person)
        {
            while (true)
            {
                Console.Write("Enter the name: ");
                nameCustomer = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(nameCustomer))
                    break;
                Console.WriteLine("Error : The Name must not empty. Please enter again ");
            }

            while (true)
            {

                Console.Write("Enter the Address: ");
                addressCustomer = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(addressCustomer))
                    break;
                Console.WriteLine("Error : The Address can not empty. Please enter again");
            }

            while (true)
            {
                Console.Write("Enter the Email: ");
                emailCustomer = Console.ReadLine() ?? string.Empty;
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!string.IsNullOrWhiteSpace(emailCustomer) && Regex.IsMatch(emailCustomer, emailPattern))
                    break;
                Console.WriteLine("Error: The Email can not empty.Please enter again");
            }
            while (true)
            {
                Console.Write("Enter the Phone Numbers: ");
                phoneCustomer = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(phoneCustomer) && Regex.IsMatch(phoneCustomer, @"^0\d{9}$"))
                    break;
                Console.WriteLine("Error: Invalid phone number format. Please enter again.");
            }

            person = new Person(nameCustomer, addressCustomer, emailCustomer, phoneCustomer);
            _persons.Add(person);
            Console.WriteLine("Add customer success");
        }

        public void DisplayCustomer()
        {
            if (_persons.Count == 0)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                foreach (var item in _persons)
                {
                    Console.WriteLine("------List Of Customer In The Store------");
                    Console.WriteLine(item);
                }
            }
        }

        public void RemoveCustomer(Person person)
        {
            Console.WriteLine("Enter the name of List to delete");
            var nameDelete = Console.ReadLine();
            var cusDelete = _persons.FirstOrDefault(person =>
                person.NameCustomer.Equals(nameDelete, StringComparison.OrdinalIgnoreCase));
            if (nameDelete != null)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                _persons.Remove(person);
                Console.Write("Delete customer success.");
            }
        }

        public List<Person> Search()
        {

            try
            {
                Console.Write("Enter the name to search: ");
                nameCustomer = Console.ReadLine() ?? String.Empty;
                var found = _persons
                    .Where(p => p.NameCustomer.Contains(nameCustomer, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (found.Count == 0)
                {
                    Console.WriteLine("Not Found");
                }
                else
                {
                    foreach (var item in found)
                    {
                        Console.WriteLine(item.ToString());
                    }
                }

                return found;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public void EditCustomer(Person person)
        {
            Console.Write("Enter the name to edit: ");
            nameCustomer = Console.ReadLine() ?? string.Empty;
            var foundCustomer = _persons
                .FirstOrDefault(p => p.NameCustomer.Equals(nameCustomer, StringComparison.OrdinalIgnoreCase));
            if (foundCustomer == null)
            {
                Console.WriteLine("Not found");
            }
            else
            {
                while (true)
                {
                    Console.Write("Enter the name: ");
                    nameCustomer = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrEmpty(nameCustomer))
                        break;
                    Console.WriteLine("Error : The Name must not empty. Please enter again ");
                }

                while (true)
                {

                    Console.Write("Enter the Address: ");
                    addressCustomer = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrEmpty(addressCustomer))
                        break;
                    Console.WriteLine("Error : The Address can not empty. Please enter again");
                }

                while (true)
                {
                    Console.Write("Enter the Email: ");
                    emailCustomer = Console.ReadLine() ?? string.Empty;
                    string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                    if (!string.IsNullOrWhiteSpace(emailCustomer) && Regex.IsMatch(emailCustomer, emailPattern))
                        break;
                    Console.WriteLine("Error: The Email can not empty.Please enter again");
                }
                while (true)
                {
                    Console.Write("Enter the Phone Numbers: ");
                    phoneCustomer = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(phoneCustomer) && Regex.IsMatch(phoneCustomer, @"^0\d{9}$"))
                        break;
                    Console.WriteLine("Error: Invalid phone number format. Please enter again.");
                }
                foundCustomer.NameCustomer = nameCustomer;
                foundCustomer.AddressCustomer = addressCustomer;
                foundCustomer.EmailCustomer = emailCustomer;
                foundCustomer.Phone = phoneCustomer;
                Console.WriteLine("Update success");
            }
        }
    }
}
