using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.OCPGoodExample
{
    public class OCPMain
    {
        static void Main()
        {
            try
            {
                Console.WriteLine("Select Payment Mode:");
                Console.WriteLine("1. UPI");
                Console.WriteLine("2. Wallet");
                Console.WriteLine("3. Card");

                Console.Write("Enter option: ");
                string option = Console.ReadLine();

                Console.Write("Enter Amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                string paymentType = GetPaymentType(option);

                PaymentFactory factory = new PaymentFactory();

                IPaymentMethod payment = factory.GetPaymentMethod(paymentType);

                payment.Pay(amount);

                Console.WriteLine("Payment Successful ✅");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.ReadLine();
        }

        static string GetPaymentType(string option)
        {
            return option switch
            {
                "1" => "UPI",
                "2" => "WALLET",
                "3" => "CARD",
                _ => throw new Exception("Invalid Option")
            };
        }
    }
}
