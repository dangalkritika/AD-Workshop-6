namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DelegateDemo demo = new DelegateDemo();

            // Task 2

            Calculate calcAdd = demo.Add;
            Calculate calcSub = demo.Subtract;

            Console.WriteLine("Add: " + calcAdd(10, 5));
            Console.WriteLine("Subtract: " + calcSub(10, 5));


            // Task 2.1

            double originalPrice = 1000;

            Console.WriteLine("\nFestival Discount: " +
                demo.CalculateFinalPrice(originalPrice, demo.FestivalDiscount));

            Console.WriteLine("Seasonal Discount: " +
                demo.CalculateFinalPrice(originalPrice, demo.SeasonalDiscount));

            Console.WriteLine("No Discount: " +
                demo.CalculateFinalPrice(originalPrice, demo.NoDiscount));


            // 30% discount using Lambda expression
            Console.WriteLine("\nLambda Discount (30% off): " +
                demo.CalculateFinalPrice(originalPrice, price => price * 0.70));
        }
    }
}
