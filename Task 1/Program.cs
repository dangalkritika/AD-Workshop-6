using System;
using System.Drawing;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle r = new Rectangle();
            r.Length = 10;
            r.Breadth = 5;

            Console.WriteLine(r.ShowDetails());
            Console.WriteLine("Area: " + r.GetArea());
            Console.WriteLine("Perimeter: " + r.GetPerimeter());
        }
    }
}
