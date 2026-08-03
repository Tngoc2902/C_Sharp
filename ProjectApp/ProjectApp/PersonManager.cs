using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectApp
{
    public class PersonManager
    {
        private readonly List<Person> people = new();

        public void AddPerson(Person person)
        {
            people.Add(person);
        }

        public List<Person> GetAll()
        {
            return new List<Person>(people);
        }

        public bool DeleteByName(string fullName)
        {
            var person = people.FirstOrDefault(p => p.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase));
            if (person != null)
            {
                people.Remove(person);
                return true;
            }
            return false;
        }
        public void EditPerson(string fullName, Person updatedPerson)
        {
            var person = people.FirstOrDefault(p => p.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase));
            if (person != null)
            {
                person.FullName = updatedPerson.FullName;
                person.Age = updatedPerson.Age;
                person.Email = updatedPerson.Email;
                person.Phone = updatedPerson.Phone;
                person.Address = updatedPerson.Address;
            }
        }

        public List<Person> SearchByName(string name)
        {
            return people
                .Where(p => p.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Person> SaveToJsons()
        {
            return people.Select(p => new Person(p.FullName, p.Age, p.Email, p.Phone, p.Address)).ToList();
        }
    }
}