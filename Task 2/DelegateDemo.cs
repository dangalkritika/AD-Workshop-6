using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Task_2
{
    // delegate that accepts two integers
    public delegate int Calculate(int a, int b);

    // delegate for discount strategy
    public delegate double DiscountStrategy(double price);

    public class DelegateDemo
    {
        public int Add(int a, int b) => a + b;

        public int Subtract(int a, int b) => a - b;

        // FestivalDiscount → 20% off
        public double FestivalDiscount(double price) => price * 0.80;

        // SeasonalDiscount → 10% off
        public double SeasonalDiscount(double price) => price * 0.90;

        // NoDiscount
        public double NoDiscount(double price) => price;



        // Task 2.1 
        public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }
    }
}

