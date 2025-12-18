namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task1
            string ns = Console.ReadLine();
            int n = Convert.ToInt32(ns);
            if ( n > 100 || n < 0 )
            {
                Console.WriteLine("Error");
            }
            else
            {
                if ( n % 3 == 0 && n % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if ( n % 3 == 0 && n % 5 != 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (n % 3 != 0 && n % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(n);
                }

            }
            //Task2
            string ns1 = Console.ReadLine();
            int n1 = Convert.ToInt32(ns1);
            string ns2 = Console.ReadLine();
            int n2 = Convert.ToInt32(ns2);
            double vids = (double)n2 / 100;
            double n1Final = n1*vids;
            Console.WriteLine(n1Final);
        }
    }
}
