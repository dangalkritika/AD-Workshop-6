using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Task_4
{
    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }

    class LinqDemo
    {
        public void SquareNumbers()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squared = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var num in squared)
            {
                Console.WriteLine(num);
            }
        }

        public void FilterBooks()
        {
            List<Book> books = new List<Book>
            {
                new Book { Title = "Book A", Price = 800 },
                new Book { Title = "Book B", Price = 1500 },
                new Book { Title = "Book C", Price = 2200 },
                new Book { Title = "Book D", Price = 500 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("\nPremium Books (Price > 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine(book.Title + " - " + book.Price);
            }
        }

        public void SortStudents()
        {
            List<Student> students = new List<Student>
            {
                new Student { Name = "Khushi" },
                new Student { Name = "Nirjala" },
                new Student { Name = "Adit" },
                new Student { Name = "Manisha" },
                new Student { Name = "Sandhya" }
            };

            var sorted = students.OrderBy(s => s.Name);

            Console.WriteLine("\nSorted Students (Alphabetical):");
            foreach (var student in sorted)
            {
                Console.WriteLine(student.Name);
            }
        }
    }
}
