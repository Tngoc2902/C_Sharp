using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Customer
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Customer(string name, string email, string phoneNumber, string address)
        {
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.Address = address;
        }
        public override string ToString()
        {
            return $"{Name} - {Email} - {PhoneNumber} - {Address} - {CreatedAt}";
        }
    }
}
