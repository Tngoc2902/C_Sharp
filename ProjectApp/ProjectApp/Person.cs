using System;

namespace ProjectApp
{
    public class Person
    {
        public string FullName { get; set; } 
        public int Age { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; } 

        public Person(string fullName, int age, string email, string phone, string address)
        {
            FullName = fullName;
            Age = age;
            Email = email;
            Phone = phone;
            Address = address;
        }

        public override string ToString()
        {
            return $"FullName: {FullName}, " +
                $"Age: {Age} , " +
                $"Email: {Email}, " +
                $"Phone Numbers: {Phone}, " +
                $"Address: {Address}";
        }
    }
}