namespace ConsoleApp12
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("倒數!");
            Countdown(30);

        }

        static void Countdown(int n)
        {
            for (int i = n; i >= 0; i--)
            {
                if (i == 0)
                {
                    Console.WriteLine("火箭升空!");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
