using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.GoodDesign
{
    public class GuestCart : ICart
    {
        public void AddToCart(string item)
        {
            Console.WriteLine(item + " added (Guest)");
        }
    }
}
