using System;
using System.Collections.Generic;
using System.Linq;

namespace Task6
{
    class Program
    {
        static void Main()
        {
            var bookings = new List<TourBooking> {
                new TourBooking { CustomerName = "Ramesh", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Anita", Destination = "Bangkok", Price = 25000, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Sita", Destination = "Dubai", Price = 45000, DurationInDay = 7, IsInternational = true },
                new TourBooking { CustomerName = "Dipesh", Destination = "Mustang", Price = 15000, DurationInDay = 5, IsInternational = false }
            };

            var result = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)
                .Select(b => new { b.CustomerName, b.Destination, b.Price, Category = b.IsInternational ? "International" : "Domestic" })
                .OrderBy(b => b.Category)
                .ThenBy(b => b.Price);

            foreach (var b in result)
                Console.WriteLine(b.CustomerName + " - " + b.Destination + " - " + b.Category + " - Rs." + b.Price);
        }
    }
}