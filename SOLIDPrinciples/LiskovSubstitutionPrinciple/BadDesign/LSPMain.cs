using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.BadDesign
{
    public class LSPMain
    {
        static void Main()
        {
            ShoppingCart cart = GetCart();

            cart.AddItem("Mobile");

            //Cart.Checkout() will throw an exception as guest cart does not support checkout.
            // if we remove the checkout override from guest cart. then it calls the parent class checkout method which should not as this is guest cart object and should not be allowed to checkout.
            cart.Checkout();
        }
        static ShoppingCart GetCart()
        {
            return new GuestCart();
        }
    }
}
