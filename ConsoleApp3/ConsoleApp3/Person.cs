using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Person
    {
        public string NameCustomer { get; set; }
        public string AddressCustomer { get; set; }

        public string EmailCustomer { get; set; }

        public string Phone { get; set; }

        public Person(string nameCustomer, string addressCustomer, string emailCustomer, string phone)
        {
            this.NameCustomer = nameCustomer;
            this.AddressCustomer = addressCustomer;
            this.EmailCustomer = emailCustomer;
            this.Phone = phone;
        }

        public override string ToString()
        {
            return $"Name: {NameCustomer} - Address: {AddressCustomer} - Email: {EmailCustomer} - Phone: {Phone}";
        }
    }
}
