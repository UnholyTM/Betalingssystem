using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using Betalingssystem;
using System.Threading;

class Program
{
    public static void Main(string[] args)
    {
        Currency cur = new();
        CreditCardPayment cc = new();
        PaypalPayment pp = new();

        var emailReq = new EmailAddressAttribute();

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
                        Thread.Sleep(500);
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
                Thread.Sleep(500);
                continue;
            }
        }

        
        if (answerString == "paypal")
        {
            Console.Clear();
            while (true)
            {
                Console.Write("Please enter the desired email: ");
                string? emailInput = Console.ReadLine()?.Trim()?.ToLower();

                if(emailReq.IsValid(emailInput))
                {
                    pp.Email = emailInput;
                    break;
                }
                else
                {
                    Console.WriteLine("Please enter a valid email");
                    Thread.Sleep(500);
                    continue;
                }
            }

            while (true)
            {
                Console.WriteLine();
                Console.Write("Please enter the desired transaction amount: ");
                string? transAmountInput = Console.ReadLine();

                if(int.TryParse(transAmountInput, out int transAmount))
                {
                    pp.Amount = transAmount;
                    break;
                }
                else
                {
                    Console.WriteLine("The desired amount either exceeds the max amount or is invalid");
                    Thread.Sleep(500);
                    continue;
                }
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Please enter the desired currency: ");
                string? currencyInput = Console.ReadLine()?.ToUpper();

                if (cur.currency.Contains(currencyInput))
                {
                    pp.Currency = currencyInput;
                    break;
                }
                else
                {
                    Console.WriteLine("The desired currency is either not supported or invalid");
                    Thread.Sleep(500);
                    continue;
                }
            }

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
                    Thread.Sleep(500);
                    continue;
                }

                if (ccInput.Length != 16)
                {
                    Console.WriteLine("Please write a valid card number of 16 digits");
                    Thread.Sleep(500);
                    continue;
                }

                if (!long.TryParse(ccInput, out long ccNumber))
                {
                    Console.WriteLine("Invalid credit card number, digits only");
                    Thread.Sleep(500);
                    continue;
                }

                cc.CardNumber = ccNumber;
                break; 
            }

            cc.ProcessPayment();
        }
    }
}
