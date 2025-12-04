using System;

namespace Task3
{
    class Program
    {
        static void Main()
        {
            int[] nums = { 2, 5, 8, 12, 15, 18, 21, 6, 9, 14 };
            Console.Write("Even: ");
            NumberProcessor.ProcessNumbers(nums, n => n % 2 == 0);
            Console.Write("Greater than 10: ");
            NumberProcessor.ProcessNumbers(nums, n => n > 10);
        }
    }
}