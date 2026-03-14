using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple
{
    public class PaymentProcessor
    {
        public void ProcessPayment(string paymentType, double amount)
        {
            if (paymentType == "CreditCard")
            {
                Console.WriteLine($"Paid {amount} using Credit Card");
            }
            else if (paymentType == "UPI")
            {
                Console.WriteLine($"Paid {amount} using UPI");
            }
            else if (paymentType == "NetBanking")
            {
                Console.WriteLine($"Paid {amount} using Net Banking");
            }

            //tomorrow if new payment type is added, we need to modify this class which violates OCP

            else if(paymentType == "Wallet")
            {

            }
        }
    }
}
