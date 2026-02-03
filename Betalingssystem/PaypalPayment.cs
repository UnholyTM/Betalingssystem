using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Betalingssystem
{
    internal class PaypalPayment : Payment
    {
        public string Email { get; set; }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing payment with Paypal");
            Console.WriteLine($"You sent {Amount}{Currency} to {Email}");
        }
    }
}
