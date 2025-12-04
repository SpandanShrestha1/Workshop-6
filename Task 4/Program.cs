using System;
using System.Collections.Generic;
using System.Linq;

namespace Task4
{
    class Program
    {
        static void Main()
        {
            var nums = new List<int> { 1, 2, 3, 4, 5 };
            var squared = nums.Select(n => n * n);
            Console.WriteLine("Squared: " + string.Join(", ", squared));

            var books = new List<Book> {
                new Book { Title = "C#", Price = 850 },
                new Book { Title = "Data Structures", Price = 1200 },
                new Book { Title = "ML", Price = 1800 }
            };
            foreach (var b in books.Where(b => b.Price > 1000))
                Console.WriteLine(b.Title + " - Rs." + b.Price);

            var students = new List<Student> {
                new Student { Name = "Ramesh", GPA = 3.9 },
                new Student { Name = "Anita", GPA = 3.85 },
                new Student { Name = "Bikash", GPA = 3.95 }
            };
            foreach (var s in students.OrderBy(s => s.Name))
                Console.WriteLine(s.Name);
        }
    }
}