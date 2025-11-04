using System.Security.Cryptography.X509Certificates;

namespace _04._11._25ClassPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
         public void ProccessPayment(object payment)
        {
            if (payment is int)
            {
                Console.WriteLine($"Payment: {payment}");
            }
            else if (payment is double)
            {
                Console.WriteLine($"Payment: {payment}");
            }
            else if (payment is decimal)
            {
                Console.WriteLine($"Payment: {payment}");
            }
            else if (payment is float)
            {
                Console.WriteLine($"Payment: {payment}");
            }
            else
                Console.WriteLine("Yanlis type-dir");
        }
    }
           
    }

    }
        


    }
}
