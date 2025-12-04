using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_6
{
    class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }

    class LinqTask6
    {
        public void GenerateReport()
        {
            List<TourBooking> tours = new List<TourBooking>
            {
                new TourBooking { CustomerName="Verish", Destination="Thailand", Price=15000, DurationInDay=5, IsInternational=true },
                new TourBooking { CustomerName="Adit", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false },
                new TourBooking { CustomerName="Kritika", Destination="Ilam", Price=6000, DurationInDay=7, IsInternational=true },
                new TourBooking { CustomerName="Khushi", Destination="Chitwan", Price=5000, DurationInDay=5, IsInternational=false },
                new TourBooking { CustomerName="Nirjala", Destination="Kathmandu", Price=4000, DurationInDay=6, IsInternational=true }
            };

            var filtered = tours
                .Where(t => t.Price > 10000 && t.DurationInDay > 4);

            var projected = filtered.Select(t => new
            {
                CustomerName = t.CustomerName,
                Destination = t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                Price = t.Price
            });

            var sorted = projected
                .OrderBy(p => p.Category)   
                .ThenBy(p => p.Price);      

            Console.WriteLine("Summary Report\n");

            foreach (var item in sorted)
            {
                Console.WriteLine($"Customer: {item.CustomerName}");
                Console.WriteLine($"Destination: {item.Destination}");
                Console.WriteLine($"Category: {item.Category}");
                Console.WriteLine($"Price: Rs. {item.Price}");
            }
        }
    }
}
