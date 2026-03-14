using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.GoodDesign
{
    public class UserCart : ICart, ICheckout, IDiscount
    {
        public void AddToCart(string item)
        {
            Console.WriteLine(item + " added");
        }

        public void Checkout()
        {
            Console.WriteLine("Order placed");
        }

        public void ApplyDiscount()
        {
            Console.WriteLine("Discount applied");
        }
    }
}
