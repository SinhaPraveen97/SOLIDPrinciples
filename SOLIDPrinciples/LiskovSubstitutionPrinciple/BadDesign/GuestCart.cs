using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.BadDesign
{
    public class GuestCart : ShoppingCart
    {
        public override void AddItem(string item)
        {
            Console.WriteLine(item + " added to the guest cart. Please login to save your cart.");
        }

        //even if we comment below override checkout method still its voilating LSP because guest cart inherits shopping cart but it can't checkout as it is guest. 
        // The base class is still promising something that GuestCart cannot really do.
        //Even if we dont override this guest cart can still call parent checkout method.

        public override void Checkout()
        {
            throw new Exception("Please login before checkout");
        }
    }
}
