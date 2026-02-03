using System;
using System.Collections.Generic;
using System.Text;

namespace Betalingssystem
{
    internal class CreditCardPayment : Payment
    {
        public long CardNumber { get; set; }


        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing payment with CC using card that ends with {CardNumber % 10000}*");
            Console.WriteLine("Transaction complete!");
        }
    }
}
