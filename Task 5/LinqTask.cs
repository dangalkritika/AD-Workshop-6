using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Task_5
{
    class CashierSales
    {
        public string CashierName { get; set; }
        public double SalesAmount { get; set; }
    }

    class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Music
    {
        public string Title { get; set; }
        public int Duration { get; set; }  // in seconds
    }

    class LinqTask5
    {
        // aggregation operators
        public void SalesReport()
        {
            List<CashierSales> sales = new List<CashierSales>
            {
                new CashierSales { CashierName = "A", SalesAmount = 5000 },
                new CashierSales { CashierName = "B", SalesAmount = 8000 },
                new CashierSales { CashierName = "C", SalesAmount = 3000 },
                new CashierSales { CashierName = "D", SalesAmount = 9000 }
            };

            int totalCashiers = sales.Count();
            double totalSales = sales.Sum(s => s.SalesAmount);
            double highest = sales.Max(s => s.SalesAmount);
            double lowest = sales.Min(s => s.SalesAmount);
            double average = sales.Average(s => s.SalesAmount);

            Console.WriteLine("Total Cashiers: " + totalCashiers);
            Console.WriteLine("Total Sales: " + totalSales);
            Console.WriteLine("Highest Sale: " + highest);
            Console.WriteLine("Lowest Sale: " + lowest);
            Console.WriteLine("Average Sale: " + average);
        }

        // quantifier operators
        public void ApplicantCheck()
        {
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Ram", Age = 17 },
                new Applicant { Name = "Sita", Age = 20 },
                new Applicant { Name = "Hari", Age = 19 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("\nAny applicant under 18? " + anyUnder18);
            Console.WriteLine("Are all applicants above 16? " + allAbove16);
        }

        // element operators
        public void MusicReport()
        {
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", Duration = 150 },
                new Music { Title = "Song B", Duration = 200 },
                new Music { Title = "Song C", Duration = 300 },
                new Music { Title = "Song D", Duration = 260 }
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstAbove4Min = songs.First(s => s.Duration > 240); // 4 min = 240 sec
            var above10Min = songs.FirstOrDefault(s => s.Duration > 600); // safe return

            Console.WriteLine("\nFirst Song: " + firstSong.Title);
            Console.WriteLine("Last Song: " + lastSong.Title);
            Console.WriteLine("First Song > 4 min: " + firstAbove4Min.Title);
            Console.WriteLine("First Song > 10 min (safe): " + (above10Min?.Title ?? "None"));
        }
    }
}

