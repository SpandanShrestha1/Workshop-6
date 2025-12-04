using System;
using System.Collections.Generic;
using System.Linq;

namespace Task5
{
    class Program
    {
        static void Main()
        {
            var sales = new List<CashierSales> {
                new CashierSales { Name = "Rina", Sales = 15000 },
                new CashierSales { Name = "Sunil", Sales = 22000 },
                new CashierSales { Name = "Meena", Sales = 18500 }
            };
            Console.WriteLine("Count: " + sales.Count());
            Console.WriteLine("Total: " + sales.Sum(s => s.Sales));
            Console.WriteLine("Max: " + sales.Max(s => s.Sales));
            Console.WriteLine("Min: " + sales.Min(s => s.Sales));
            Console.WriteLine("Avg: " + sales.Average(s => s.Sales));

            var applicants = new List<Applicant> {
                new Applicant { Name = "Ram", Age = 22 },
                new Applicant { Name = "Shyam", Age = 17 }
            };
            Console.WriteLine("Any under 18? " + applicants.Any(a => a.Age < 18));
            Console.WriteLine("All above 16? " + applicants.All(a => a.Age > 16));

            var songs = new List<Song> {
                new Song { Title = "Song1", Duration = 180 },
                new Song { Title = "Song2", Duration = 260 }
            };
            Console.WriteLine("First: " + songs.First().Title);
            Console.WriteLine("Last: " + songs.Last().Title);
            Console.WriteLine("First > 4min: " + songs.First(s => s.Duration > 240).Title);
            var long10 = songs.FirstOrDefault(s => s.Duration > 600);
            Console.WriteLine("First > 10min: " + (long10?.Title ?? "Not found"));
        }
    }
}