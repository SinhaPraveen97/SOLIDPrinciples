using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.OCPGoodExample
{
    public class CreditCardPayment : IPaymentMethod
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card");
        }
    }
}
