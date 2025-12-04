using System;

namespace Task3
{
    class NumberProcessor
    {
        public static void ProcessNumbers(int[] nums, Func<int, bool> condition)
        {
            foreach (int n in nums)
                if (condition(n)) Console.Write(n + " ");
            Console.WriteLine();
        }
    }
}