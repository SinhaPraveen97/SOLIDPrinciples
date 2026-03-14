using SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign
{
    public class LSPMain
    {
        static void Main()
        {
            ICart cart = GetCart();

            cart.AddItem("Mobile");

            //So one usercart object = can behave as both cart and checkout)
            if (cart is ICheckout checkout)
            {
                checkout.Checkout();
            }
            else
            {
                Console.WriteLine("Please login to checkout");
            }

        }
        static ICart GetCart()
        {
           // UserCart implements both ICart and ICheckout.
            //return new UserCart();

            return new GuestCart();
        }
    }
}
