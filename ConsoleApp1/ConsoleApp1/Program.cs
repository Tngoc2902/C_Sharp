using ConsoleApp1;
using System;
using System.Collections;
using System.Globalization;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {


            ArrayList arr = new ArrayList();
            Console.Write("Nhập số lương người: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                string name;
                do
                {
                    Console.Write($"Nhập tên người thứ {i + 1}: ");
                    name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Tên không được để trống. Vui lòng nhập lại.");
                    }
                } while (string.IsNullOrWhiteSpace(name));

                Console.Write($"Nhập tuổi người thứ {i + 1}: ");
                int age = int.Parse(Console.ReadLine());
                arr.Add(new Person(name, age));
            }
            Console.WriteLine("Danh sách người ban đầu:");
            foreach (Person item in arr)
            {
                Console.Write(item.ToString());
            }

            Queue myQueue = new Queue(arr);
            Console.WriteLine("\nDanh sách người trong hàng đợi: " + myQueue.Count);

            Console.WriteLine("\nDanh sách: " + myQueue.Peek());

            int length = myQueue.Count;
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(i + 1 + ": " + myQueue.Dequeue());
            }
            Console.WriteLine();

            Console.WriteLine("Danh sách người trong hàng đợi sau khi Dequeue: " + myQueue.Count);



            arr.Sort(new SortPerson());
            Console.WriteLine();
            Console.WriteLine("\nDanh sách người sau khi sắp xếp theo tuổi:");

            foreach (Person item in arr)
            {
                Console.WriteLine(item.ToString());
            }

            Console.ReadLine();

            Stack Mystack = new Stack();

            Mystack.Push("Hello");
            Mystack.Push("World");

            //count đếm số lượng phần tử trong Stack
            Console.WriteLine("Số lượng phần tử trong Stack: " + Mystack.Count);

            // peck lấy phần tử trên cùng của Stack mà không xóa nó
            Console.WriteLine("Phân tử trên cùng của Stack: " + Mystack.Peek());

            Console.WriteLine("popping");
            // Pop xóa phần tử của Stack
            int legth = Mystack.Count;
            for (int i = 0; i < legth; i++)
            {
                Console.WriteLine("" + Mystack.Pop());
            }
            Console.WriteLine("Số lượng phần tử trong Stack sau khi Pop: " + Mystack.Count);


            //dictionary example
            Dictionary<string, string> myDictionary = new Dictionary<string, string>();
            myDictionary.Add("name", "John Doe");
            myDictionary.Add("age", "30");
            myDictionary.Add("city", "New York");
            foreach (KeyValuePair<string, string> item in myDictionary)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }


        }
        public int[] TwoSum(int[] nums, int target)
        {
            ArrayList arr = new ArrayList();
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                int index = arr.IndexOf(complement);
                if (index != -1)
                {
                    return new int[] { index, 1 };
                }
                arr.Add(nums[i]);
            }
            throw new ArgumentException("No two sum solution found");
        }


        public int MaxArea(int[] height)
        {
            int maxArea = 0;
            int left = 0;
            int right = height.Length - 1;
            while (left < right)
            {
                int width = right - left;
                int currentHegiht = Math.Min(height[left], height[right]);
                int currentArea = width * currentHegiht;
                maxArea = Math.Max(maxArea, currentArea);
                if (height[left] < height[right])
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            return maxArea;
        }

        public string LongestCommonPrefix(string[] strs)
        {
            {
                if (strs == null || strs.Length == 0)
                    return "";

                string prefix = strs[0];
                for (int i = 1; i < strs.Length; i++)
                {
                    while (!strs[i].StartsWith(prefix))
                    {
                        if (prefix.Length == 0)
                            return "";
                        prefix = prefix.Substring(0, prefix.Length - 1);
                    }
                }
                return prefix;
            }
        }
    }
}