using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Betalingssystem
{
    internal class Payment
    {
        public int Amount { get; set; }
        public string Currency { get; set; }

        public virtual void ProcessPayment()
        {
            Console.Write("Processing generic payment");
            Thread.Sleep(250);
            Console.Write(".");
            Thread.Sleep(250);
            Console.Write(".");
            Thread.Sleep(250);
            Console.WriteLine(".");
            Thread.Sleep(250);

        }
    }
}
