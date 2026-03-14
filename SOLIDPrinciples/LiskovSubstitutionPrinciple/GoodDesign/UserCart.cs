using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign
{
    public class UserCart : ICart, ICheckout
    {
        public void AddItem(string item)
        {
            Console.WriteLine(item + " added");
        }

        public void Checkout()
        {
            Console.WriteLine("Order placed");
        }
    }
}
