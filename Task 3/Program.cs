namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProcessDemo demo = new ProcessDemo();

            int[] values = { 2, 5, 12, 18, 7, 20 };

            Console.WriteLine("Even Numbers:");
            demo.ProcessNumbers(values, n => n % 2 == 0);

            Console.WriteLine("\nNumbers > 10:");
            demo.ProcessNumbers(values, n => n > 10);
        }
    }
}
