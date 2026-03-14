using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.OCPGoodExample
{
    public class UPIPayment : IPaymentMethod
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using UPI");
        }
    }
}
