using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04._11._25ClassPractice
{
    internal class Payment
    {
        public double Amount { get; set; }
        public Payment(double amount)
        {
            Amount = amount;
        }
        public void Pay(double amount)
        {
            Amount = amount;
        }
        
    }
}
