using System;

namespace ProjectApp
{
    public class Person
    {
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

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
            return $"{FullName}, {Age} tuổi, Email: {Email}, SĐT: {Phone}, Địa chỉ: {Address}";
        }
    }
}