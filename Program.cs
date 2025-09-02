using System;
namespace TempuratureCheck
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter tempurature in Fahreheit:");
            int temp = int.Parse(Console.ReadLine());

            switch (temp)
            {
                case > 0 and <= 10:
                    Console.WriteLine("Freezing weather");
                    break;

                case >= 11 and <= 20:
                    Console.WriteLine("Very Cold weather");
                    break;

                case >= 21 and <= 35:
                    Console.WriteLine("Cold weather");
                    break;

                case >= 36 and <= 50:
                    Console.WriteLine("Normal in Weather");
                    break;

                case >= 51 and <= 65:
                    Console.WriteLine("Its Hot");
                    break;

                case >= 66 and <= 80:
                    Console.WriteLine("Its Very Hot");
                    break;

                default:
                    Console.WriteLine("Temperature out of defined range!");
                    break;
            }
        }
    }
}
    