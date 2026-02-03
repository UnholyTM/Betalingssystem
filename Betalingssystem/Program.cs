using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using Betalingssystem;
using System.Threading;

class Program
{
    public static void Main(string[] args)
    {
        CreditCardPayment cc = new();
        PaypalPayment pp = new();
        cc.CardNumber = 2225986336779995;
        pp.Amount = 244;
        pp.Currency = "DKK";
        pp.Email = "dinmorsflapper@gmail.dk";

        string? answerString = null;
        string? input;
        string? ccInput;

        while (true)
        {
            Console.WriteLine("What do you wish to pay with\n1. Paypal\n2. Credit Card");
            input = Console.ReadLine()?.ToLower()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("You must write something");
                Thread.Sleep(500);
                continue;
            }

            
            if (int.TryParse(input, out int answerInt))
            {
                switch (answerInt)
                {
                    case 1:
                        answerString = "paypal";
                        break;
                    case 2:
                        answerString = "creditcard";
                        break;
                    default:
                        Console.WriteLine("Invalid number option");
                        continue;
                }
                break; 
            }
            else if (input == "paypal")
            {
                answerString = "paypal";
                break;
            }
            else if (input == "creditcard" || input == "credit card")
            {
                answerString = "creditcard";
                break;
            }
            else
            {
                Console.WriteLine("Invalid option");
                continue;
            }
        }

        
        if (answerString == "paypal")
        {
            pp.ProcessPayment();
        }
        else if (answerString == "creditcard")
        {
            Console.Clear();

            
            while (true)
            {
                Console.Write("Please enter your 16-digit credit card number: ");
                ccInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(ccInput))
                {
                    Console.WriteLine("You must enter something!");
                    continue;
                }

                if (ccInput.Length != 16)
                {
                    Console.WriteLine("Please write a valid card number of 16 digits");
                    continue;
                }

                if (!long.TryParse(ccInput, out long ccNumber))
                {
                    Console.WriteLine("Invalid credit card number, digits only");
                    continue;
                }

                cc.CardNumber = ccNumber;
                break; 
            }

            cc.ProcessPayment();
        }
    }
}
