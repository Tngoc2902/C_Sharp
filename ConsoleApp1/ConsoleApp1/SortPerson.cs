using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class SortPerson : IComparer
    {
        public int Compare(object? x, object? y)
        {
            Person? p1 = x as Person;
            Person? p2 = y as Person;

            if (p1 == null || p2 == null)
            {
                throw new ArgumentException("Both parameters must be Person objects");
            }

            return p1.Age.CompareTo(p2.Age);
        }
    }
}
