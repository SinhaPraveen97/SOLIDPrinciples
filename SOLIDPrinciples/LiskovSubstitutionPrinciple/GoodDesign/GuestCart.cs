using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign
{
    public class GuestCart : ICart
    {
        public void AddItem(string item)
        {
            Console.WriteLine(item + " added to the guest cart. Please login to save your cart.");
        }
    }
}
