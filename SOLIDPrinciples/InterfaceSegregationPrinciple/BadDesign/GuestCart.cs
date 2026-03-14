using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.BadDesign
{
    public class GuestCart : IShoppingService
    {
        public void AddToCart(string item)
        {
           Console.WriteLine(item + " added to the guest cart. Please login to save your cart.");
        }

        public void ApplyDiscount()
        {
            throw new NotImplementedException();
        }

        public void Checkout()
        {
            throw new NotImplementedException();
        }

        public void GenerateInvoice()
        {
            throw new NotImplementedException();
        }

        public void ShipOrder()
        {
            throw new NotImplementedException();
        }
    }
}
