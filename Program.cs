using System;
using System.Collections.Generic;

namespace ConsoleC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ----- Problem 1 -----
            Console.WriteLine("Enter an integer to check if palindrome:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine(IsPalindrome(x));
            Console.WriteLine();

            // ----- Problem 2 -----
            Console.WriteLine("Enter a number to sum its digits:");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine($"The sum of the digits of the number {num} is : {SumDigits(num)}");
            Console.WriteLine();

            // ----- Problem 3 -----
            Console.WriteLine("Enter array size:");
            int n = int.Parse(Console.ReadLine());

            int[] nums = new int[n];

            Console.WriteLine("Enter array elements:");
            for (int i = 0; i < n; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(ContainsDuplicate(nums));
        }

        // ---------------------------
        // PROBLEM 1
        static bool IsPalindrome(int x)
        {
            if (x < 0) return false;

            int original = x;
            int reversed = 0;

            while (x > 0)
            {
                int digit = x % 10;
                reversed = reversed * 10 + digit;
                x /= 10;
            }

            return original == reversed;
        }

        // ---------------------------
        // PROBLEM 2
        static int SumDigits(int num)
        {
            int sum = 0;

            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }

            return sum;
        }

        // ---------------------------
        // PROBLEM 3
        static bool ContainsDuplicate(int[] nums)
        {
            HashSet<int> set = new HashSet<int>();

            foreach (int n in nums)
            {
                if (set.Contains(n))
                    return true;

                set.Add(n);
            }

            return false;
        }
    }
}
